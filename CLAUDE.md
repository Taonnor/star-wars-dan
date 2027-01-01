# CLAUDE.md

Diese Datei gibt Claude Code Hinweise für die Arbeit in diesem Repository.

## Projektüberblick

`star-wars-dan` ist eine Workshop-Beispiel-App auf `tprog-framework`; was sie kann, steht in der
[README](README.md), Anforderungen, Architektur und Testkonzept unter `Documentation/`.

## Lösungsstruktur

Siehe README, „Projekte“.

## Framework-Nutzung

Dieses Repo referenziert `tprog-framework` (`TProg.Framework.*`). Der Workspace-Ordner (eine Ebene
höher, `../`) enthält `tprog-framework/` als Geschwister-Repo - siehe die übergreifende
`../CLAUDE.md`. Die Konventionen stehen nicht hier und nicht in der `CLAUDE.md` des Frameworks,
sondern in den Skills `tprog-csharp-coding` und `tprog-wpf-coding`.

Ob ein neues Feature ins Framework oder hierher gehört, entscheidet die Workflow-Regel in
`../CLAUDE.md`, „Framework vs. App“.

## Code-Stil

Die `.editorconfig` ist eine bytegleiche Kopie der Vorlage aus `tprog-framework`. Sie wird neu
kopiert, nicht hier angepasst (AD-10).
`Directory.Build.props` setzt `EnforceCodeStyleInBuild` und `TreatWarningsAsErrors`, und das Paket
`TProg.Framework.Analyzers` prüft im Build die Code-Regeln des Frameworks (`TPROG…`).

## Bauen, Testen, CI

Befehle vom Repo-Root aus, siehe README, „Bauen und Testen" — dort steht auch, was das Nightly
(`.github/workflows/nightly.yml`) zusätzlich prüft und was ein neues Testprojekt braucht. Ein Pull
Request startet auf GitHub nichts; er wird vor dem Merge lokal geprüft.

## Ausführen ohne Visual Studio

Die .NET Desktop Runtime installieren — welche Version, steht in README.md.
