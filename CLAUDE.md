# CLAUDE.md

Diese Datei gibt Claude Code Hinweise für die Arbeit in diesem Repository.

## Projektüberblick

`star-wars-dan` ist eine Beispiel-/Workshop-App (Star-Wars-Personendaten über die SWAPI), gebaut
auf `tprog-framework`. Sie dient primär zur Demonstration/zum Workshop, nicht als Produktivsystem.

Aus dem README: Personen-Klick öffnet einen modalen Dialog per Doppelklick (bewusste Abweichung von
der ursprünglichen Spezifikation, aus Usability-Gründen). Der Datenzugriff ist austauschbar
gekapselt in `TProg.StarWarsDan.Data.Swapi` (z.B. gegen eine DB-Implementierung).

## Lösungsstruktur

```
TProg.StarWarsDan.App          Composition Root / Startpunkt, nutzt tprog-framework.
TProg.StarWarsDan.Domain       Domänenmodelle.
TProg.StarWarsDan.Data.Api     Abstraktion des Datenzugriffs.
TProg.StarWarsDan.Data.Swapi   Konkrete SWAPI-Implementierung des Datenzugriffs.
TProg.StarWarsDan.Ui           UI/ViewModels, nutzt tprog-framework (MVVM, Dialoge).
TProg.StarWarsDan.Test         Tests.
```

## Framework-Nutzung

Dieses Repo referenziert `tprog-framework` (`TProg.Framework.*`). Der Workspace-Ordner (eine Ebene
höher, `../`) enthält `tprog-framework/` als Geschwister-Repo - siehe die übergreifende
`../CLAUDE.md`. Die Konventionen stehen nicht hier und nicht in der `CLAUDE.md` des Frameworks,
sondern in den Skills `tprog-csharp-coding` und `tprog-wpf-coding`.

**Bevor du ein neues Feature (ViewModel, Dialog, Service, Control) implementierst**: prüfe zuerst,
ob eine passende Basis dafür bereits in `../tprog-framework` existiert (Workflow-Regel in `../CLAUDE.md`).
Falls nicht und das Feature allgemein genug ist, ergänze es dort statt es hier zu duplizieren -
beachte dabei aber, dass dies eine Workshop-/Beispiel-App ist: nicht jedes hier benötigte Feature
muss zwingend generisch genug fürs Framework sein.

## Code-Stil

Übernimmt die Konventionen aus `tprog-framework` (eigene `.editorconfig` vorhanden).
`Directory.Build.props` setzt `EnforceCodeStyleInBuild` und `TreatWarningsAsErrors`, und das Paket
`TProg.Framework.Analyzers` prüft im Build die Code-Regeln des Frameworks (`TPROG…`).

## Bauen, Testen, CI

Befehle vom Repo-Root aus, siehe README, „Bauen und Testen" — dort steht auch, was das Nightly
(`.github/workflows/nightly.yml`) zusätzlich prüft und was ein neues Testprojekt braucht. Ein Pull
Request startet auf GitHub nichts; er wird vor dem Merge lokal geprüft.

## Ausführen ohne Visual Studio

Die .NET Desktop Runtime installieren — welche Version, steht in README.md.
