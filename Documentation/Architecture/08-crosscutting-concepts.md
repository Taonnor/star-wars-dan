# 8. Cross-cutting Concepts

## 8.1 Domain Model

`Person` with a `Name`, `Height` (cm), `Mass` (kg), `BirthYear` as **text** (for example `19BBY` or
`unknown`) and a `Gender` of `Female` or `Male`. The birth year stays text because the SWAPI delivers it
in that form. `Person.BirthYearBeforeYavin` reads it as a number, independently of the culture, with a point or a
comma as the decimal separator; a text that is not such a number yields `null` and does not count in the key
figure. The data object is mutable, and the edit
dialog writes into the very objects the provider returned.

## 8.2 Composition

MEF with `[Export]` and `[ImportingConstructor]`: `SwapiPersonProvider` as `IPersonProvider`,
`PersonListViewModel` as `IPersonListViewModel`, `MainScreenViewModel` as itself. The container is a
`MefContainer` of the framework, created with its default, the assembly prefix
`TProg`. The catalogue holds every `TProg.*.dll` in the application folder
(`MefInitialization.GetAssemblyCatalog`); a file that cannot be read, or a search without any component,
ends the start with a `CompositionException`. Services of the framework (`ISplashScreenService`, `IApplicationResourceService`,
`IDialogService`) are resolved from the same container. A part whose import has no export (for example
`IPersonProvider` without `Data.Swapi`) fails already in the `MefContainer` constructor, through
`MefInitialization.CheckMefConsistency`, with a `CompositionException` ("Importing Error. Exactly one
export of type … expected"); that happens in `App.OnStartup`, outside the `try`/`catch` of
`OnStarted`. A missing framework service is requested through `GetExportedValue`, which returns
`null`; the `?? throw new InvalidOperationException(…)` branches of the bootstrapper turn that into a
message that names the service.

## 8.3 Error Handling

* An `ErrorReporter` of the framework is created first and listens to unhandled exceptions during the
  whole life of the application. From the call of `UseDialogService` in `OnStarted` on, after the splash screen
  and the application resources, it shows errors in the look of the application; before that, a plain message box.
* Errors in start-up and in showing the window end with a message and `Shutdown(-1)`.
* At shutdown a plain `MessageBox` is used, because the container is released right after.
* There is **no logging**.
* An HTTP error status of the SWAPI raises at the start; there is no retry and no timeout of its own
  (`R-06`).

## 8.4 Threading

One UI thread. The HTTP call is awaited and resumes on the UI context; the application starts no
thread of its own. The two `async void` methods (`OnStarted`, the `ContentRendered` handler) are
dictated by their signatures and catch every exception.

## 8.5 Resource Release

The dispose pattern is used in `MainScreenViewModel`, `PersonListViewModel`, `SwapiPersonProvider` and
`SwapiClient`. Subscribed events are unsubscribed in the matching `Dispose` or `OnStopped`. The chain
at the end is `BootstrapperBase.Stop()` → `OnStopped()` → `Dispose()` → disposal of the container;
`MainWindowContext` does not dispose `CurrentMainScreen` itself. Whether the container then disposes
the parts it created is not examined; see `R-16` for the one place where the release is not visible
in this repository.

## 8.6 User Interface

* **German texts, German number format.** `PersonListView` and `EditPersonDialogView` set
  `Language="de-DE"`; `MainScreenView` sets none because it shows no numbers ([AD-07](09-architecture-decisions.md#ad-07--the-user-interface-is-german)).
* **Gender in the dialog** is translated by a `DataTrigger`; the enum values stay as they are. Values
  that come from the SWAPI, such as the birth year `19BBY`, stay untranslated.
* **Double click** is attached through behaviors (`Microsoft.Xaml.Behaviors`, a transitive dependency
  of the framework package, [AD-06](09-architecture-decisions.md#ad-06--the-behaviors-package-comes-transitively-through-the-framework)).
* **Style:** the views bring no style of their own. The list, the text boxes and the combo box take the
  implicit styles of the framework, including hover, selection and the ring that shows the keyboard focus
  ([AD-15](09-architecture-decisions.md#ad-15--the-list-takes-its-look-from-the-framework)).
* **Keyboard focus:** a `ContentControl` that only carries content sets `Focusable="False"`; otherwise the
  tab key would stop on an area that shows no focus.

## 8.7 Testability

Interfaces for injected collaborators (`PersonListViewModel` creates its dialog view model itself, and the
MEF constructor of `SwapiPersonProvider` creates its `SwapiClient`; the tests reach that through an `internal` constructor), `internal sealed` implementations, `InternalsVisibleTo` for the test
projects (set only by `Mvvm` and `Data.Swapi`), NSubstitute doubles. `Data.Swapi` also opens itself to `DynamicProxyGenAssembly2`, the
assembly in which NSubstitute creates the double of the `internal` interface `ISwapiClient`. The bootstrapper and `App` are not reachable by a test; see
[chapter 10.3](10-quality-requirements.md#103-actual-test-coverage).

## 8.8 Documentation and Code Quality

Warnings are errors, the `.editorconfig` and the analyzers apply to every project, whitespace is
checked in the CI ([AD-10](09-architecture-decisions.md#ad-10--analyzers-and-warnings-as-errors-apply-to-every-project)).
There is no XML documentation file (`GenerateDocumentationFile` is not set), although the code carries
XML comments. Documentation is split as in the other repositories: requirements in German, this
architecture in English, the test concept next to them.

## 8.9 Conventions over Configuration

Two things work by name, not by registration. Neither is checked at build time.

* **View and view model.** `ApplicationResourceService.CreateApplicationResources` of the framework,
  called in `OnStarted`, scans the loaded assemblies whose name starts with `TProg`. A class that ends
  with `ViewModel` and derives from `ViewModelBase` is paired with the type of the same full name in
  which `ViewModel` is replaced by `View` (so `….ViewModels.PersonListViewModel` becomes
  `….Views.PersonListView`); the pair becomes a `DataTemplate` in the application resources. A view
  model without a view, or a `FrameworkElement` ending with `View` without a view model, aborts the
  start (`InvalidOperationException`, "Could not create viewmodel/view mapping").
* **Resource dictionaries.** The same call merges every `.xaml` dictionary under `Assets/` of every
  `TProg*` assembly into the application resources. The styles of the framework reach the views
  this way; this repository has no dictionary of its own.

Consequence: a rename that breaks a pair is noticed only at run time (at start, for views and view
models); a dictionary placed outside `Assets/` is not merged.
