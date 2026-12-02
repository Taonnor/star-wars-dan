#
# Lists the NuGet packages of this repository - direct and transitive - that
# have a known vulnerability. The restore of the CI audits them as well, but
# only when someone pushes; this script runs on a schedule, so a vulnerability
# that becomes known later is reported in a repository without commits too.
#
# This file is a copy of a template that is maintained outside this
# repository. Do not change the copy; a copy that differs is reported.
#
# Expects a restored repository (dotnet restore) in the current directory.
#
# Exit 0: no finding. Exit 1: findings; stdout carries one line per package and
# version: the issue title, a tab, the severity, a tab, the advisory links
# separated by spaces. Exit 2: listing failed or its output is unexpected -
# never a finding.
#
# Usage:  sicherheit-faellig.ps1 [-Datei <file>]
#         -Datei replaces the call to dotnet list package with its saved JSON
#         output, to try the script by hand.

param(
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
    $json = (& dotnet list package --vulnerable --include-transitive --format json --no-restore) -join "`n"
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
        foreach ($art in 'topLevelPackages', 'transitivePackages') {
            if (Hat $framework $art) {
                $pakete += @($framework.$art)
            }
        }
        foreach ($paket in $pakete) {
            if (-not (Hat $paket 'vulnerabilities') -or @($paket.vulnerabilities).Count -eq 0) {
                continue
            }
            $id = $paket.id
            $version = $paket.resolvedVersion
            if ($id -cnotmatch '^[A-Za-z0-9._-]+\z' -or $version -cnotmatch '^[A-Za-z0-9.+-]+\z') {
                Scheitern "unerwarteter Paketname oder Version: $id $version"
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
    [Console]::Error.WriteLine("${name}: keine Pakete mit bekannter Sicherheitsluecke")
    exit 0
}

[Console]::Error.WriteLine("${name}: $($befunde.Count) Paket(e) mit bekannter Sicherheitsluecke")
foreach ($schluessel in ($befunde.Keys | Sort-Object)) {
    $eintrag = $befunde[$schluessel]
    "Sicherheitsluecke: $schluessel`t$($eintrag.Schwere)`t$($eintrag.Links -join ' ')"
}
exit 1
