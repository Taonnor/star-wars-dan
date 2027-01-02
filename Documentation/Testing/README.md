# Test Concept — star-wars-dan

This document describes how the application is tested and which requirements no test covers. The
requirements are in [`Requirements/`](../Requirements/README.md), the architecture in
[`Architecture/`](../Architecture/README.md). It is the technical side of verification and therefore in
English, like the architecture.

It is deliberately short. The concept of the framework
(the test concept of `tprog-framework`)
is the model; this document names what the repository takes over and where it **differs**.

## 1. Difference from the Standard

**The scenarios are not executed.** The framework and other repositories run their Gherkin scenarios as
tests with Reqnroll and build a traceability matrix. This repository has none of that: no Reqnroll, no
bindings, no check of the feature files, no matrix. The feature files are documentation. Whether to
change that is a separate undertaking; until then a behaviour can change without a scenario turning red (`R-15` in
[chapter 11](../Architecture/11-technical-risks-and-technical-debt.md)).

**What connects a test to its scenario is the id.** Every scenario carries one
([Requirements](../Requirements/README.md)), and a new or changed test that checks a scenario names it
as its category, such as `[Category("BEA-10")]`. A test that checks only part of a scenario or an edge case
carries none.

## 2. Test Pyramid

| Level | State |
| --- | --- |
| Unit tests of the domain types, view models and data access | in place — `TProg.StarWarsDan.Mvvm.Test` and `TProg.StarWarsDan.Data.Swapi.Test`, NUnit with NSubstitute, without WPF |
| Tests of the views in a shown window | in place for the keyboard focus, the names in the list and name, mass and gender in the dialog — `TProg.StarWarsDan.Test`, with `TProg.Framework.Testing` |
| Scenarios through the view model | not present |
| Scenarios at the user interface | not present |

## 3. Structure

| What | Where |
| --- | --- |
| Tests of `Mvvm` and `Core` | `TProg.StarWarsDan.Mvvm.Test`, a folder per project under test: `Mvvm/`, `Core/` |
| Tests of `Data.Swapi` | `TProg.StarWarsDan.Data.Swapi.Test` |
| Tests of the views | `TProg.StarWarsDan.Test`, in `View/`; the only test project that needs Windows |
| Access to `internal` types | `InternalsVisibleToAttribute` in `Mvvm` and `Data.Swapi`; in `Data.Swapi` also for the proxies of NSubstitute, because `ISwapiClient` is `internal` |
| Test doubles | NSubstitute doubles for `ISwapiClient`, `IPersonProvider`, `IDialogService`, `IPersonListViewModel` |
| The WPF application of the view tests | `AssemblyWide` in the root namespace of `TProg.StarWarsDan.Test`, an empty class derived from `TestApplicationSetUp` |
| The windows of the view tests | `MainWindow` and `DialogWindow` of the framework around the view, as in the running application |

`TestApplication.LoadStyles` takes styles and views only from assemblies that are already loaded. A view test
therefore loads the assemblies it needs first; otherwise it would depend on the order of the tests.

A test project declares `<IsTestProject>true</IsTestProject>` explicitly and belongs to the solution,
or the check step of the CI fails ([AD-05](../Architecture/09-architecture-decisions.md#ad-05--a-green-ci-run-must-mean-that-tests-ran-and-the-whitespace-is-checked)).

## 4. Running

The commands are in the README, section "Bauen und Testen": locally in `Debug`, in the nightly run in
`Release` with `RunConfiguration.TreatNoTestsAsError=true`. A run that finds no test is a failure.

The tests of the tab key need a window that becomes active. On a locked computer they fail with a
`TimeoutException` after `TestApplication.Timeout`.

## 5. Which Test Covers Which Feature File

Per feature file, not per scenario; no tool checks it.

| Feature file | Covered by | What is checked |
| --- | --- | --- |
| [`personenliste-und-kennzahlen.feature`](../Requirements/EndUser/personenliste-und-kennzahlen.feature) (names, key figures, tab key) | `PersonListViewModelTests`, `PersonKeyFiguresTests`, `PersonComponentTests`, `PersonTests`, `MainScreenViewTests` | The list shows the names (part of LIS-01), in the order of the source (LIS-02). The tab key stops only where the focus is visible (LIS-15). Average height; average birth year without `BBY`, with decimals, with `unknown`, missing and unreadable values; the ratio `1:2`, also reduced (LIS-12) |
| [`personenliste-und-kennzahlen.feature`](../Requirements/EndUser/personenliste-und-kennzahlen.feature) (height and mass) | `SwapiPersonProviderTests` | Height and mass are read as the source writes them, with German and English regional settings (LIS-16); a value that is no number counts as 0 |
| [`person-bearbeiten.feature`](../Requirements/EndUser/person-bearbeiten.feature) (partly) | `EditPersonDialogViewModelTests`, `PersonListViewModelTests`, `EditPersonDialogViewTests` | The gender is readable (BEA-13); the tab key stops only where the focus is visible (BEA-14). "OK" (BEA-05 to BEA-07, BEA-10), "Abbrechen" (BEA-08, BEA-09), the dialog without a selection (BEA-11). The dialog title, the values of the person |
| [`start-und-laden.feature`](../Requirements/EndUser/start-und-laden.feature) (partly) | `SwapiPersonProviderTests`, `PersonListViewModelTests`, `MainScreenViewModelTests` | Conversion of a person, loading through the provider, the forwarded load |

## 6. Not Covered by a Test

Everything below has no test, as the test projects show:

* Start-up order, every error path, exit codes, shutdown — `fehler-und-beenden.feature` completely, and the
  start part of `start-und-laden.feature`
* The double click, that the dialog closes, the labels, the visual behaviour of the list
  — the rest of `person-bearbeiten.feature` and the appearance part of `personenliste-und-kennzahlen.feature`
* The key figures of an empty list, genders other than `male` and `female`, following pages
* Everything else in the views: labels, layout, texts

No test is ignored, and no scenario is tagged `@nicht-verifiziert`, because no scenario is bound.
