# 5. Building Block View

## 5.1 Level 1: Projects

```mermaid
graph TB
    subgraph app["App (WinExe, composition root)"]
        boot["StarWarsDanBootstrapper"]
        main["MainScreenViewModel + View"]
    end
    ui["Ui<br/>PersonListViewModel,<br/>EditPersonDialogViewModel, views"]
    swapi["Data.Swapi<br/>SwapiPersonProvider, SwapiClient"]
    dapi["Data.Api<br/>IPersonProvider"]
    dom["Domain<br/>Person, Gender"]
    test["Test"]
    fw["TProg.Framework.*<br/>(packages)"]

    app --> ui
    app --> swapi
    app --> dapi
    ui --> dapi
    ui --> dom
    swapi --> dapi
    dapi --> dom
    test --> app
    test --> ui
    test --> swapi
    app -.-> fw
    ui -.-> fw
```

| Project | Responsibility | Visibility |
| --- | --- | --- |
| `TProg.StarWarsDan.App` | Start point and composition root: `App`, `StarWarsDanBootstrapper`, `MainScreenViewModel` and its view | Bootstrapper and view model `internal` |
| `TProg.StarWarsDan.Ui` | The person list and the edit dialog: view models and views | `IPersonListViewModel` is public (`Api/`), the view models are `internal` |
| `TProg.StarWarsDan.Domain` | `Person` and `Gender` | public |
| `TProg.StarWarsDan.Data.Api` | `IPersonProvider`: the persons, a `PersonsChanged` event and `LoadAsync` | public |
| `TProg.StarWarsDan.Data.Swapi` | The SWAPI connection: `SwapiPersonProvider`, `SwapiClient`, the JSON types | `ISwapiClient` is public (`Api/`), the rest `internal` |
| `TProg.StarWarsDan.Test` | NUnit tests of the domain, view models, views and data access; `TProg.Framework.Testing` provides the WPF application for the views | `IsTestProject` is set explicitly |

**Why this structure.** The layering exists for goal 1, the exchangeable source: everything that
knows the SWAPI is in `Data.Swapi`, everything the user interface needs of data is in `Data.Api` and
`Domain`. That `App` and `Test` reference `Data.Swapi` directly is the price of MEF discovery and of
testing the provider (`R-13`).

## 5.2 App

| Type | Role |
| --- | --- |
| `App` | The WPF application. Creates the `ErrorReporter` in its constructor, so that it listens during the whole start-up, and builds the bootstrapper in `OnStartup`, so that only exceptions of the running application reach the reporter. `OnExit` stops the bootstrapper and disposes the reporter. |
| `StarWarsDanBootstrapper` | Derives from `BootstrapperBase` and builds a `MefContainer`. `OnStarted` shows the splash screen, creates the application resources, hands the dialog service to the reporter, resolves `MainScreenViewModel`, shows the main window and loads. `OnStopped` detaches and disposes. |
| `MainScreenViewModel` | Entry point of the MEF chain; holds the `IPersonListViewModel` and forwards `LoadAsync`. |
| `MainScreenView` | Shows the person list view model through a `ContentControl`; sets a minimum size. |

## 5.3 Ui

| Type | Role |
| --- | --- |
| `PersonListViewModel` | Exported as `IPersonListViewModel`. Holds the copied person list, the selection and the three key figures; opens the edit dialog through a `ShowModalDialogUiCommand`; applies the result. |
| `EditPersonDialogViewModel` | Derives from `DialogViewModelBase` with the title "Person bearbeiten"; holds height, birth year and gender of the person being edited. |
| `PersonListView` | List and header with the key figures; the list takes its look from the framework ([AD-15](09-architecture-decisions.md#ad-15--the-list-takes-its-look-from-the-framework)); the double click reaches the command through behaviors. |
| `EditPersonDialogView` | The dialog content; shows the gender as "weiblich" / "männlich". |

## 5.4 Domain, Data.Api, Data.Swapi

| Type | Role |
| --- | --- |
| `Person` | Name, height, mass, birth year (text) and gender; `BirthYearBeforeYavin` reads the text as a number, or `null`. Name is `init` only; the other stored values are mutable, and the edit dialog writes into these objects. |
| `Gender` | `Female` (value 0) and `Male`. Nothing else exists, which is why an unknown value becomes `Female` (`R-02`). |
| `IPersonProvider` | The seam of [AD-01](09-architecture-decisions.md#ad-01--data-access-sits-behind-ipersonprovider). |
| `SwapiPersonProvider` | Exported as `IPersonProvider`. Loads `people/`, converts the JSON types into `Person`; `Persons` raises `PersonsChanged` when it changes. |
| `SwapiClient` / `ISwapiClient` | A thin wrapper around `HttpClient` with a fixed base address; the interface exists to replace it in tests. |
| `JsonResponseMessage`, `JsonResponsePerson` | The JSON shape. Most properties of `JsonResponsePerson` are never read. |
