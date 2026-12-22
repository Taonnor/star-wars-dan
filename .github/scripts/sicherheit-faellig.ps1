#
# Lists the NuGet packages of this repository - direct and transitive - that
# have a known vulnerability. The restore of the nightly run audits them as
# well, but only after a new commit on main; this script runs every week, so a
# vulnerability that becomes known later is reported in a repository without
# commits too.
#
# With -Abgekuendigt it lists the deprecated packages instead, and only the
# direct ones: a deprecated transitive package can be replaced only by the
# package that brings it.
#
# This file is a copy of a template that is maintained outside this
# repository. Do not change the copy; a copy that differs is reported.
#
# Expects a restored repository (dotnet restore) in the current directory.
#
# Exit 0: no finding. Exit 1: findings; stdout carries one line per package and
# version: the issue title, a tab, the severity, a tab, the advisory links
# separated by spaces. With -Abgekuendigt: one line per package with the issue
# title, the versions, the reasons and the successors, each separated by a tab;
# the successors are empty if NuGet names none. Exit 2: listing failed or its
# output is unexpected - never a finding.
#
# Usage:  sicherheit-faellig.ps1 [-Abgekuendigt] [-Datei <file>]
#         -Datei replaces the call to dotnet list package with its saved JSON
#         output, to try the script by hand.

param(
    [switch] $Abgekuendigt,
    [string] $Datei
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$name = Split-Path -Leaf $PSCommandPath

function Scheitern([string] $text) {
    [Console]::Error.WriteLine("${name}: $text")
    exit 2
}

function Hat([object] $objekt, [string] $eigenschaft) {
    return $null -ne $objekt -and $null -ne $objekt.PSObject.Properties[$eigenschaft]
}

# An unhandled error would end the script with exit 1, which means "finding".
# A missing property under StrictMode is such an error, so every one of them
# ends as exit 2 instead.
trap {
    Scheitern "unerwarteter Fehler: $_"
}

if ($Abgekuendigt) {
    $auswahl = @('--deprecated')
    $arten = @('topLevelPackages')
    $merkmal = 'deprecationReasons'
    $sache = 'Pakete mit Abkuendigung (nur direkte)'
}
else {
    $auswahl = @('--vulnerable', '--include-transitive')
    $arten = @('topLevelPackages', 'transitivePackages')
    $merkmal = 'vulnerabilities'
    $sache = 'Pakete mit bekannter Sicherheitsluecke'
}

if ($Datei) {
    if (-not (Test-Path -LiteralPath $Datei -PathType Leaf)) {
        Scheitern "nicht gefunden: $Datei"
    }
    $json = Get-Content -LiteralPath $Datei -Raw
}
else {
    # --no-restore: without it the command restores again, this time with the
    # audit, and under TreatWarningsAsErrors that fails exactly when a package
    # is vulnerable. With --format json an unreachable source ends in a
    # non-zero exit code; the plain text output would retry instead.
    $json = (& dotnet list package @auswahl --format json --no-restore) -join "`n"
    if ($LASTEXITCODE -ne 0) {
        Scheitern "dotnet list package scheiterte (Exit $LASTEXITCODE)"
    }
}

try {
    $daten = $json | ConvertFrom-Json
}
catch {
    Scheitern 'die Ausgabe ist kein JSON'
}

if (-not (Hat $daten 'version') -or $daten.version -ne 1 -or -not (Hat $daten 'projects')) {
    Scheitern 'die Ausgabe hat nicht die erwartete Form (version 1 mit projects)'
}

if (Hat $daten 'problems') {
    $fehler = @($daten.problems | Where-Object { (Hat $_ 'level') -and $_.level -eq 'error' })
    if ($fehler.Count -gt 0) {
        foreach ($problem in $fehler) {
            [Console]::Error.WriteLine("${name}: $($problem.text)")
        }
        Scheitern "dotnet list package meldet $($fehler.Count) Fehler"
    }
}

# The text ends up in an issue title and body. Anything outside these shapes
# is not what NuGet delivers and is rejected rather than escaped. \z, not $:
# in .NET $ also matches before a final line break.
$rang = @{ 'Low' = 1; 'Moderate' = 2; 'High' = 3; 'Critical' = 4 }
$befunde = @{}

foreach ($projekt in @($daten.projects)) {
    if (-not (Hat $projekt 'frameworks')) {
        continue
    }
    foreach ($framework in @($projekt.frameworks)) {
        $pakete = @()
        foreach ($art in $arten) {
            if (Hat $framework $art) {
                $pakete += @($framework.$art)
            }
        }
        foreach ($paket in $pakete) {
            if (-not (Hat $paket $merkmal) -or @($paket.$merkmal).Count -eq 0) {
                continue
            }
            $id = $paket.id
            $version = $paket.resolvedVersion
            if ($id -cnotmatch '^[A-Za-z0-9._-]+\z' -or $version -cnotmatch '^[A-Za-z0-9.+-]+\z') {
                Scheitern "unerwarteter Paketname oder Version: $id $version"
            }
            if ($Abgekuendigt) {
                if (-not $befunde.ContainsKey($id)) {
                    $befunde[$id] = [pscustomobject]@{
                        Versionen = [System.Collections.Generic.SortedSet[string]]::new()
                        Gruende = [System.Collections.Generic.SortedSet[string]]::new()
                        Nachfolger = [System.Collections.Generic.SortedSet[string]]::new()
                    }
                }
                $eintrag = $befunde[$id]
                [void] $eintrag.Versionen.Add($version)
                foreach ($grund in @($paket.deprecationReasons)) {
                    if ($grund -cnotmatch '^[A-Za-z]+\z') {
                        Scheitern "unerwarteter Grund bei ${id}: $grund"
                    }
                    [void] $eintrag.Gruende.Add($grund)
                }
                if (Hat $paket 'alternativePackage') {
                    $nachfolger = $paket.alternativePackage.id
                    if ($nachfolger -cnotmatch '^[A-Za-z0-9._-]+\z') {
                        Scheitern "unerwarteter Nachfolger bei ${id}: $nachfolger"
                    }
                    [void] $eintrag.Nachfolger.Add($nachfolger)
                }
                continue
            }
            $schluessel = "$id $version"
            if (-not $befunde.ContainsKey($schluessel)) {
                $befunde[$schluessel] = [pscustomobject]@{ Schwere = ''; Links = [System.Collections.Generic.SortedSet[string]]::new() }
            }
            foreach ($luecke in @($paket.vulnerabilities)) {
                $schwere = $luecke.severity
                $link = $luecke.advisoryurl
                if (-not $rang.ContainsKey($schwere)) {
                    Scheitern "unerwartete Schwere bei ${schluessel}: $schwere"
                }
                if ($link -cnotmatch '^https://[A-Za-z0-9./_?=&%#:-]+\z') {
                    Scheitern "unerwarteter Advisory-Link bei ${schluessel}: $link"
                }
                $eintrag = $befunde[$schluessel]
                if ($eintrag.Schwere -eq '' -or $rang[$schwere] -gt $rang[$eintrag.Schwere]) {
                    $eintrag.Schwere = $schwere
                }
                [void] $eintrag.Links.Add($link)
            }
        }
    }
}

if ($befunde.Count -eq 0) {
    [Console]::Error.WriteLine("${name}: keine $sache")
    exit 0
}

[Console]::Error.WriteLine("${name}: $($befunde.Count) $sache")
foreach ($schluessel in ($befunde.Keys | Sort-Object)) {
    $eintrag = $befunde[$schluessel]
    if ($Abgekuendigt) {
        "Abgekuendigtes Paket: $schluessel`t$($eintrag.Versionen -join ' ')`t$($eintrag.Gruende -join ' ')`t$($eintrag.Nachfolger -join ' ')"
        continue
    }
    "Sicherheitsluecke: $schluessel`t$($eintrag.Schwere)`t$($eintrag.Links -join ' ')"
}
exit 1
