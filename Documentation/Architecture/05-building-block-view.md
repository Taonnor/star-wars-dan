# 5. Building Block View

## 5.1 Level 1: Projects

```mermaid
graph TB
    app["App (WinExe, composition root)<br/>StarWarsDanBootstrapper"]
    view["View<br/>the three views"]
    mvvm["Mvvm<br/>the three view models, PersonComponent"]
    core["Core<br/>IPersonProvider, Person, Gender, PersonKeyFigures"]
    swapi["Data.Swapi<br/>SwapiPersonProvider, SwapiClient"]
    vtest["Test"]
    mtest["Mvvm.Test"]
    stest["Data.Swapi.Test"]
    fw["TProg.Framework.*<br/>(packages)"]

    app --> view
    app --> swapi
    view --> mvvm
    mvvm --> core
    swapi --> core
    vtest --> view
    mtest --> mvvm
    stest --> swapi
    mvvm -.-> fw
```

| Project | Responsibility | Visibility |
| --- | --- | --- |
| `TProg.StarWarsDan.App` | Start point and composition root: `App` and `StarWarsDanBootstrapper`; references the framework packages Core, Mvvm, Style and Wpf directly | Bootstrapper `internal` |
| `TProg.StarWarsDan.View` | The views of the main screen, the person list and the edit dialog; references the framework packages Mvvm, Style and Wpf directly | public |
| `TProg.StarWarsDan.Mvvm` | The view models of these three views and the component for an entry of the list; of the framework's runtime packages it references only Core and Mvvm, no WPF | `IPersonListViewModel` is public (`Api/`), everything else is `internal` |
| `TProg.StarWarsDan.Core` | `IPersonProvider` (the persons, a `PersonsChanged` event and `LoadAsync`), `Person` and `Gender`; the calculation of the key figures | public: the contract in `Api/`, `PersonKeyFigures` in `KeyFigures/` |
| `TProg.StarWarsDan.Data.Swapi` | The SWAPI connection: `SwapiPersonProvider`, `SwapiClient`, the JSON types | `internal` |
| `TProg.StarWarsDan.Mvvm.Test` | NUnit tests of `Mvvm` and `Core`, without WPF | `IsTestProject` is set explicitly |
| `TProg.StarWarsDan.Data.Swapi.Test` | NUnit tests of the SWAPI connection, without WPF | `IsTestProject` is set explicitly |
| `TProg.StarWarsDan.Test` | NUnit tests of the views; `TProg.Framework.Testing` provides the WPF application for them | `IsTestProject` is set explicitly |

**Why this structure.** The layering exists for goal 1, the exchangeable source: everything that
knows the SWAPI is in `Data.Swapi`, everything the user interface needs of data is in `Core`. That `App` and `Data.Swapi.Test` reference
`Data.Swapi` directly is the price of MEF discovery and of testing the provider (`R-13`). The split into
`View`, `Mvvm` and `Core` is the one the framework sets for every application
([AD-17](09-architecture-decisions.md#ad-17--the-application-consists-of-app-core-mvvm-and-view)).

## 5.2 App

| Type | Role |
| --- | --- |
| `App` | The WPF application. Creates the `ErrorReporter` in its constructor, so that it listens during the whole start-up, and builds the bootstrapper in `OnStartup`, so that only exceptions of the running application reach the reporter. `OnExit` stops the bootstrapper and disposes the reporter. |
| `StarWarsDanBootstrapper` | Derives from `BootstrapperBase` and builds a `MefContainer`. `OnStarted` shows the splash screen, creates the application resources, hands the dialog service to the reporter, resolves `MainScreenViewModel`, shows the main window and loads. `OnStopped` detaches and disposes. |

## 5.3 Mvvm, View

| Type | Role |
| --- | --- |
| `MainScreenViewModel` | Entry point of the MEF chain; holds the `IPersonListViewModel` and forwards `LoadAsync`. |
| `PersonListViewModel` | Exported as `IPersonListViewModel`. Holds a component per person, the selection and the three key figures, which `PersonKeyFigures` calculates; opens the edit dialog through a `ShowModalDialogUiCommand`; applies the result. |
| `EditPersonDialogViewModel` | Derives from `DialogViewModelBase` with the title "Person bearbeiten"; holds height, birth year and gender of the person being edited and shows its name and mass. |
| `PersonComponent` / `IPersonComponent` | An entry of the list: the name for the view, the `Person` behind it for the view model ([AD-18](09-architecture-decisions.md#ad-18--the-views-bind-to-view-models-and-components-never-to-a-person)). |
| `MainScreenView` | Shows the person list view model through a `ContentControl`; sets a minimum size. |
| `PersonListView` | List and header with the key figures; the list takes its look from the framework ([AD-15](09-architecture-decisions.md#ad-15--the-list-takes-its-look-from-the-framework)); the double click reaches the command through behaviors. |
| `EditPersonDialogView` | The dialog content; shows the gender as "weiblich" / "männlich". |

## 5.4 Core, Data.Swapi

| Type | Role |
| --- | --- |
| `Person` | Name, height, mass, birth year (text) and gender; `BirthYearBeforeYavin` reads the text as a number, or `null`. Name is `init` only; the other stored values are mutable, and the edit dialog writes into these objects. |
| `PersonKeyFigures` | Calculates the average height, the average birth year and the ratio of female to male persons for the list. |
| `Gender` | `Female` (value 0) and `Male`. Nothing else exists, which is why an unknown value becomes `Female` (`R-02`). |
| `IPersonProvider` | The seam of [AD-01](09-architecture-decisions.md#ad-01--data-access-sits-behind-ipersonprovider). |
| `SwapiPersonProvider` | Exported as `IPersonProvider`. Loads `people/`, converts the JSON types into `Person`; `Persons` raises `PersonsChanged` when it changes. |
| `SwapiClient` / `ISwapiClient` | A thin wrapper around `HttpClient` with a fixed base address; the interface exists to replace it in tests. |
| `JsonResponseMessage`, `JsonResponsePerson` | The JSON shape. Most properties of `JsonResponsePerson` are never read. |
