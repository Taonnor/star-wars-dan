# 6. Runtime View

## 6.1 Start-up and Loading

```mermaid
sequenceDiagram
    participant App
    participant Boot as StarWarsDanBootstrapper
    participant MEF as MefContainer
    participant Win as MainWindow
    participant Prov as SwapiPersonProvider
    participant Api as SWAPI

    App->>App: constructor: create ErrorReporter
    App->>Boot: OnStartup: build and Start()
    Boot->>MEF: ISplashScreenService, ShowSplashScreen
    Boot->>MEF: IApplicationResourceService, CreateApplicationResources
    Boot->>MEF: IDialogService to the ErrorReporter
    Boot->>MEF: MainScreenViewModel
    Boot->>Win: Show (window and ContentRendered handler)
    Boot->>Prov: LoadAsync (through the view models)
    Prov->>Api: GET people/
    Api-->>Prov: first page of JSON
    Prov-->>Boot: Persons set, PersonsChanged
    Win-->>Boot: ContentRendered
    Boot->>Boot: close splash screen, activate window
```

* The order inside `OnStarted` is fixed by the code. The creation of the application resources carries
  a comment that it is performance intensive.
* A missing part fails before `OnStarted`: the `MefContainer` constructor, which runs when the
  bootstrapper is built in `App.OnStartup`, checks every import of the catalogue
  (`MefInitialization.CheckMefConsistency`) and throws a `CompositionException` ("Importing Error.
  Exactly one export of type … expected …"). A framework service that is missing is requested in
  `OnStarted` through `GetExportedValue`, which returns `null` if nobody offers it; the
  `?? throw new InvalidOperationException(…)` branches of the bootstrapper then name the missing service
  (`R-10`).
* The window is shown **before** the data is loaded, so that it appears at once and fills later. The
  splash screen closes on `ContentRendered`, which is independent of the loading.
* When `PersonsChanged` is raised, `PersonListViewModel` reads the persons of the provider once, creates a
  `PersonComponent` for each and recomputes the key figures. Once matters: `SwapiPersonProvider` creates new `Person`
  objects at every pass. In `Person` objects of a second pass an edit would not reach the key figures.
  With an empty list `PersonListViewModel` computes nothing, so the header keeps its initial values.

## 6.2 Editing a Person

```mermaid
sequenceDiagram
    actor User
    participant List as PersonListView
    participant PLVM as PersonListViewModel
    participant EVM as EditPersonDialogViewModel

    User->>List: select a person
    List->>PLVM: SelectedPerson set
    PLVM->>EVM: EditedPerson set (loads values if it changed)
    User->>List: double click
    List->>PLVM: ShowDialogCommand (behavior)
    PLVM->>User: modal dialog "Person bearbeiten"
    User->>PLVM: OK or Abbrechen (DialogResult)
    alt Accepted
        PLVM->>PLVM: copy height, birth year, gender into the person
        PLVM->>PLVM: recompute key figures
    else Cancelled
        PLVM->>PLVM: nothing
    end
```

An empty height becomes `0`, an empty birth year becomes empty text. The dialog is **not** reset on
cancel; its values are reloaded only when the selection changes (`R-04`).

## 6.3 Failure and Shutdown

* **Failure in `OnStarted`** (a missing framework service, an unreachable SWAPI, an HTTP error; a
  missing part is not among them, see 6.1): the message
  "Beim Starten der Anwendung ist ein Fehler aufgetreten: …" is shown through the `ErrorReporter`. The
  shutdown mode is set to `OnExplicitShutdown` first, because if no main window is open yet,
  closing the message would end the process with exit code 0; then `Shutdown(-1)`. Whether the main
  window is open depends on where the error arose: an error in `LoadAsync` (an unreachable SWAPI, an
  HTTP error) occurs after `Show()`, so the window is already visible and whether the splash screen is
  still open depends on `ContentRendered` and is not determined; an error before `Show()` (the
  splash screen, the application resources, the imports of the framework services) occurs before any
  main window exists.
* **Failure in the `ContentRendered` handler:** the same path with "Beim Anzeigen des Fensters …".
* **Regular shutdown:** the close button of the window raises `RequestClosingApplication`, the
  bootstrapper calls `Shutdown(0)`. `OnExit` calls `BootstrapperBase.Stop()`, which runs `OnStopped()`
  (detaches the handlers, hides the window, disposes the main window context) and then `Dispose()`,
  which disposes the container. `MainWindowContext` has no `Dispose` of its own and does not dispose
  `CurrentMainScreen`. `MainScreenViewModel` disposes `PersonListViewModel`, which detaches from the
  provider and disposes the dialog view model, but no code of this repository calls `Dispose` on the
  `MainScreenViewModel` or on the provider. `SwapiPersonProvider` and `SwapiClient` implement the
  dispose pattern and release the `HttpClient`. The chain up to the disposal of the container is
  determined; whether the container then disposes the disposable parts it created (the
  `MainScreenViewModel`, the provider) was not checked (`R-16`).
* **Failure before `OnStarted`:** a missing part is reported by the `MefContainer` constructor in
  `App.OnStartup`, outside the `try`/`catch` of `OnStarted`. What the user then sees is not
  determined; the `ErrorReporter` of `App` already exists at that point, and what it does with an
  exception of `OnStartup` was not examined.
* **Failure in `OnStopped`:** a plain `MessageBox` with the title "Fehler" — not the dialog service,
  because the container is released right afterwards (comment in the code).
* **Threading.** `OnStarted` and the `ContentRendered` handler are `async void` because the signatures
  are given by the framework and by the event; both wrap their body in `try`/`catch`. The HTTP call
  resumes on the UI context. The application creates no threads of its own and uses neither `.Result`
  nor `.Wait`.

Failure at start (before `Show()`):

```mermaid
sequenceDiagram
    actor User
    participant Boot as StarWarsDanBootstrapper
    participant App

    Boot->>Boot: error in OnStarted before Show()
    Boot->>App: ShutdownMode = OnExplicitShutdown
    Boot->>User: message "Beim Starten der Anwendung ..." (ErrorReporter)
    User->>Boot: closes the message
    Boot->>App: Shutdown(-1)
```

Failure while loading (after `Show()`):

```mermaid
sequenceDiagram
    actor User
    participant Boot as StarWarsDanBootstrapper
    participant Win as MainWindow
    participant App

    Boot->>Win: Show()
    Boot->>Boot: LoadAsync fails (SWAPI, HTTP)
    Note over Win: window visible with an empty list
    Boot->>App: ShutdownMode = OnExplicitShutdown
    Boot->>User: message "Beim Starten der Anwendung ..."
    User->>Boot: closes the message
    Boot->>App: Shutdown(-1)
```

Regular shutdown:

```mermaid
sequenceDiagram
    actor User
    participant Win as MainWindowContext
    participant Boot as StarWarsDanBootstrapper
    participant App

    User->>Win: close button (CloseCommand)
    Win->>Boot: RequestClosingApplication
    Boot->>App: Shutdown(0)
    App->>Boot: OnExit: Stop()
    Boot->>Boot: OnStopped(): detach handlers, Hide, dispose context
    Boot->>Boot: Dispose(): dispose the container
```
