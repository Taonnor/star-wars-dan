# 4. Solution Strategy

## 4.1 Technology Decisions

| Decision | Choice | Reason |
| --- | --- | --- |
| UI technology | WPF with MVVM on the base types of `tprog-framework` (`ViewModelBase`, `DialogViewModelBase`, `ShowModalDialogUiCommand`, `MainWindowContext`, `BootstrapperBase`) | The README states that the author's own framework was used. Alternatives: not recorded. |
| Composition | MEF with `[Export]` and `[ImportingConstructor]` ([AD-14](09-architecture-decisions.md#ad-14--mef-finds-its-parts-by-the-prefix-tprog-in-the-application-folder)) | It is the composition mechanism of the framework. |
| Data source | The SWAPI over `HttpClient`, behind `IPersonProvider` ([AD-01](09-architecture-decisions.md#ad-01--data-access-sits-behind-ipersonprovider)) | The README names the exchange of the source as the architectural point. |
| Tests | NUnit and NSubstitute | As in the framework ([AD-16](09-architecture-decisions.md#ad-16--test-doubles-come-from-nsubstitute)). |
| Packages | The framework packages from the `nuget/` folder ([AD-04](09-architecture-decisions.md#ad-04--the-framework-packages-come-from-the-nuget-folder-of-the-repository)) | A clone must restore without setup. |

## 4.2 Decomposition

Five production projects and three test projects, layered so that the compiler enforces the direction
([AD-17](09-architecture-decisions.md#ad-17--the-application-consists-of-app-core-mvvm-and-view)):

```
App  ->  View  ->  Mvvm  ->  Core
  |                            ^
  +------->  Data.Swapi  ------+
```

`App` is the composition root. `View` and `Mvvm` know the data access only through `Core`.

## 4.3 How Each Quality Goal Is Reached

* **Exchangeable data source.** `PersonListViewModel` receives an `IPersonProvider`; MEF supplies the
  implementation that is exported in the application folder. Met for the user interface, not for the
  build: `App` and `Data.Swapi.Test` reference `Data.Swapi` directly (`R-13`).
* **Testability.** Injected collaborators are interfaces, implementations are `internal sealed`, and the
  projects `Mvvm` and `Data.Swapi` give `InternalsVisibleToAttribute` to their test projects, `Mvvm` also to `App` and
  to the tests of the views, `Data.Swapi` also to the proxies of NSubstitute. Mocks replace
  `ISwapiClient`, `IPersonProvider`, `IDialogService` and `IPersonListViewModel`.
* **Early detection of errors.** Warnings fail the build, the analyzers run everywhere, the CI refuses
  an empty test run and checks whitespace, a weekly job reports vulnerable packages, and a missing MEF
  part fails at start, in the constructor of the `MefContainer`, with a `CompositionException` that
  names the contract (`MefInitialization.CheckMefConsistency`).
* **A clone builds anywhere.** `NuGet.config`, `global.json` and the checked-in packages.

## 4.4 Organisational Approaches

* One repository, one author; work runs through issues and pull requests, each change checked
  locally before the merge and by the nightly run after it.
* Shared rules live in the workspace kit, not in this repository; `CLAUDE.md` only points to them.
* The documentation was written in a separate step ([#8](https://github.com/Taonnor/star-wars-dan/issues/8))
  and describes the state of the code; it changed no code.
