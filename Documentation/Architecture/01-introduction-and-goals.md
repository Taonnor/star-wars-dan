# 1. Introduction and Goals

`star-wars-dan` is a WPF application that reads person data of the Star Wars universe from the public
SWAPI, shows it in a list and opens a person in a dialog for editing. It started as a **workshop
submission** and serves as a demonstration, not as a productive system (README, first paragraph).

Two purposes follow from that, and they decide which finding in
[chapter 11](11-technical-risks-and-technical-debt.md) matters:

* **The application is a worked example.** It is public and is meant to show the standard of this
  workspace: layering, tests, CI, documentation. A shortcut here is visible to every reader.
* **The application is not a product.** There is no user base, no data to protect and no persistence.
  A finding that would be serious in a product, such as a missing timeout, is weighed against that.

The second point is stated in the README; the first is the maintainer's intent for this repository
(issue [#8](https://github.com/Taonnor/star-wars-dan/issues/8)) and is not recorded in the code.

## 1.1 Requirements Overview

The capabilities below are reconstructed from the code. Each links to the Gherkin scenarios that
describe it from the user's point of view; those are German, this documentation is English — the link
crosses the boundary between the technical and the functional view deliberately.

| ID | Capability | Scenarios |
| --- | --- | --- |
| F1 | Start with a splash screen, show the main window at once and fill the list when the data source has answered | [`start-und-laden.feature`](../Requirements/EndUser/start-und-laden.feature) |
| F2 | Show the persons by name and three key figures over the list (average height, average birth year, female / male ratio) | [`personenliste-und-kennzahlen.feature`](../Requirements/EndUser/personenliste-und-kennzahlen.feature) |
| F3 | Edit height, birth year and gender of a person in a modal dialog opened by a double click; the key figures follow | [`person-bearbeiten.feature`](../Requirements/EndUser/person-bearbeiten.feature) |
| F4 | Report a failure at start, at showing the window and at shutdown, and end with a defined exit code | [`fehler-und-beenden.feature`](../Requirements/EndUser/fehler-und-beenden.feature) |

**What the application deliberately does not do:** it stores nothing, writes nothing back to the SWAPI,
has no settings, no command line and no search or sorting. See [chapter 3.3](03-context-and-scope.md).

## 1.2 Quality Goals

In priority order. The order is reconstructed from what the repository invests in, not recorded by the
maintainer; where nothing is recorded, the motivation says so.

| # | Goal | Motivation | Where it shows in the architecture |
| --- | --- | --- | --- |
| 1 | **Exchangeable data source** | The README names the exchange of the SWAPI connection, for example against a database, as the architectural point of the submission. | `IPersonProvider` in `TProg.StarWarsDan.Core`; `View` and `Mvvm` have no reference to `Data.Swapi` ([AD-01](09-architecture-decisions.md#ad-01--data-access-sits-behind-ipersonprovider)). Not fully met — see `R-13`. |
| 2 | **Testability of the logic** | Not recorded. The structure shows it: services and view models are `internal` with `InternalsVisibleTo` for the test projects and, in `Data.Swapi`, for the proxies of NSubstitute, and injected collaborators are interfaces; `PersonListViewModel` creates its dialog view model and the MEF constructor of `SwapiPersonProvider` its `SwapiClient` itself. | Constructor injection with interfaces (`IPersonProvider`, `IDialogService`; `ISwapiClient` through an `internal` test constructor); the tests with NSubstitute doubles in `TProg.StarWarsDan.Mvvm.Test` and `TProg.StarWarsDan.Data.Swapi.Test`, which run without WPF. |
| 3 | **Early detection of errors** | Not recorded as a goal. The build, the CI and the weekly review all invest in it. | Warnings are errors, analyzers run in every project, the CI refuses an empty test run ([AD-05](09-architecture-decisions.md#ad-05--a-green-ci-run-must-mean-that-tests-ran-and-the-whitespace-is-checked), [AD-09](09-architecture-decisions.md#ad-09--a-weekly-review-reports-vulnerable-packages), [AD-10](09-architecture-decisions.md#ad-10--analyzers-and-warnings-as-errors-apply-to-every-project)). |
| 4 | **A clone builds on any machine** | A workshop example is cloned by strangers. | `NuGet.config` with `<clear />` and the checked-in `nuget/` folder ([AD-04](09-architecture-decisions.md#ad-04--the-framework-packages-come-from-the-nuget-folder-of-the-repository)). |

## 1.3 Stakeholders

| Role | Expectation |
| --- | --- |
| The reviewer of the submission | That the stated deviations and assumptions are in the README and that the architecture matches what the README claims. The README's own section is kept unchanged except for the runtime version and its link; where the code differs from it, chapter 11 says so (`R-13`). |
| The maintainer | That the repository shows the workspace standard and stays buildable. Single author today. |
| The workshop participant who clones the repository | That `dotnet restore`, build and test work without setup on Windows. |
| The user of the application | Described in the [requirements](../Requirements/README.md); one group only. |
