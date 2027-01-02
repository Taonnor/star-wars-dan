# 10. Quality Requirements

## 10.1 Quality Tree

```mermaid
graph LR
    root["Quality"]
    exch["Exchangeable<br/>data source"]
    test["Testability"]
    early["Early detection<br/>of errors"]
    clone["A clone builds<br/>anywhere"]

    root --> exch
    root --> test
    root --> early
    root --> clone

    exch --> e1["The user interface does not<br/>know the SWAPI"]
    exch --> e2["Exchange touches one project"]

    test --> t1["Injected collaborators<br/>are interfaces"]
    test --> t2["Internals are visible<br/>to the tests"]

    early --> f1["Warnings fail the build"]
    early --> f2["An empty test run fails"]
    early --> f3["Vulnerable packages<br/>become issues"]
    early --> f4["A missing import<br/>is named"]

    clone --> c1["No machine setup"]
    clone --> c2["SDK pinned"]
```

## 10.2 Quality Scenarios

Status: ✅ met and evidenced · ⚠️ implemented but unverified, or never exercised · ❌ not met

### Exchangeability (X)

| ID | Type | Scenario | Expected reaction | Status |
| --- | --- | --- | --- | --- |
| QS-X-01 | U | The user interface needs persons | It asks `IPersonProvider`, never the SWAPI | ✅ `View.csproj` and `Mvvm.csproj` have no reference to `Data.Swapi`; the compiler holds it ([AD-17](09-architecture-decisions.md#ad-17--the-application-consists-of-app-core-mvvm-and-view)) |
| QS-X-02 | C | A developer replaces the SWAPI by a database | Only the data project changes | ❌ `App.csproj` and `Data.Swapi.Test.csproj` reference `Data.Swapi` as well, and discovery needs the assembly in the output folder (`R-13`, [AD-14](09-architecture-decisions.md#ad-14--mef-finds-its-parts-by-the-prefix-tprog-in-the-application-folder)). Never carried out. |

### Testability (T)

| ID | Type | Scenario | Expected reaction | Status |
| --- | --- | --- | --- | --- |
| QS-T-01 | U | A view model is tested without a window | It runs with NSubstitute doubles for its collaborators | ✅ the tests of `PersonListViewModel`, `MainScreenViewModel` and `EditPersonDialogViewModel` |
| QS-T-02 | U | The provider is tested without network | A double replaces `ISwapiClient` | ✅ the tests of `SwapiPersonProvider` |
| QS-T-03 | U | The start-up sequence and the error paths are tested | — | ❌ `StarWarsDanBootstrapper` and `App` are not reached by any test (`R-11`) |

### Reliability (R)

| ID | Type | Scenario | Expected reaction | Status |
| --- | --- | --- | --- | --- |
| QS-R-01 | U | The SWAPI is unreachable at start | The user sees a message with the reason and the application ends with exit code -1 | ⚠️ implemented in `ShowErrorAndShutDownAsync`, no test |
| QS-R-02 | U | The user types a free text as birth year | The key figures stay valid | ✅ the person does not count in the average; `PersonListViewModelTests` and `PersonTests` |
| QS-R-03 | U | The SWAPI answers with more than one page | All persons are shown | ❌ only the first page is read (`R-03`) |
| QS-R-04 | U | The SWAPI is slow or silent | The application stays responsive and ends cleanly | ⚠️ the load is awaited, so the UI stays responsive; there is no timeout of its own (`R-06`) |

### Early Detection (E)

| ID | Type | Scenario | Expected reaction | Status |
| --- | --- | --- | --- | --- |
| QS-E-01 | C | A change introduces a warning | The build fails | ✅ `TreatWarningsAsErrors` in `Directory.Build.props` (CV-02) |
| QS-E-02 | C | A test project is left out of the solution | The CI fails | ✅ the check step of the workflow (OC-03) |
| QS-E-03 | C | A run executes no test | The CI fails | ✅ `TreatNoTestsAsError` (OC-03) |
| QS-E-04 | C | A package gets a known vulnerability | An issue appears within a week, as long as the workflow is active ([AD-09](09-architecture-decisions.md#ad-09--a-weekly-review-reports-vulnerable-packages)) | ⚠️ implemented in the weekly review (OC-04); whether it has ever reported a finding is not determined |

### Portability (P)

| ID | Type | Scenario | Expected reaction | Status |
| --- | --- | --- | --- | --- |
| QS-P-01 | C | A fresh clone is restored on another machine | The restore works without setup | ✅ `NuGet.config`, `nuget/`, `global.json` ([AD-04](09-architecture-decisions.md#ad-04--the-framework-packages-come-from-the-nuget-folder-of-the-repository)); a clone with an empty package cache was verified once for the behaviors package (commit message of the removal) |

There is no scenario about response time or data size: nothing in the repository states a target.

## 10.3 Actual Test Coverage

The suite consists of three projects (NUnit, NSubstitute): `TProg.StarWarsDan.Mvvm.Test` for `Mvvm` and `Core`,
`TProg.StarWarsDan.Data.Swapi.Test` for `Data.Swapi`, and `TProg.StarWarsDan.Test` for the views.

| Area | Tested by | What is checked |
| --- | --- | --- |
| `Person` | `PersonTests` | Reading the birth year: with and without `BBY`, point and comma, texts that are no number |
| `PersonKeyFigures` | `PersonKeyFiguresTests` | The average height; the average birth year with an unknown and with no known one; the reduced ratio, also with only one gender |
| `SwapiPersonProvider` | `SwapiPersonProviderTests` | Conversion of one JSON person; height and mass with decimals and thousands, with German and English regional settings; missing and unreadable values count as 0; the constructor does not load; `LoadAsync` sets `Persons` and raises `PersonsChanged` once |
| `PersonListViewModel` | `PersonListViewModelTests` | The persons come from the provider, in its order, and are read once; the average height, the average birth year with `BBY`, decimals, `unknown`, missing and unreadable values; "OK" with changed values, an empty height, an unreadable birth year and without a selection; "Abbrechen", also with the dialog opened again; the ratio `1:2`, also reduced; `LoadAsync` goes through the provider |
| `EditPersonDialogViewModel` | `EditPersonDialogViewModelTests` | The dialog title "Person bearbeiten"; change notification; `EditedPerson` supplies the values |
| `PersonComponent` | `PersonComponentTests` | Name and person come from the person given |
| `MainScreenViewModel` | `MainScreenViewModelTests` | The injected view model is returned; `Dispose` and `LoadAsync` are forwarded |
| `MainScreenView`, `PersonListView` | `MainScreenViewTests` | In the main window the list shows the names; with and without persons the tab key stops only where the focus is visible |
| `EditPersonDialogView` | `EditPersonDialogViewTests` | The gender has light letters on a dark ground, in the field and in the open list; name and mass are shown; the tab key stops only where the focus is visible |

**Not covered:** the bootstrapper and `App` (start-up order, every error path, exit codes); the key figures of an empty list; genders other than `male`
and `female`; following pages; everything else in the views, such as labels and layout, and the double click. No test is
ignored, and there are no feature files bound to tests.

**Recommended next steps, in order:**

1. Test `ConvertIntoPersonList` with a gender the enum does not know (`R-02`).
2. Decide whether the scenarios become executable ([Testing](../Testing/README.md)).
