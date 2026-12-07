# 11. Technical Risks and Technical Debt

Every entry below was verified at the location given. Severity:

🔴 high — can break at runtime ·
🟠 medium — limits the application or leads the reader astray ·
🟡 low — cosmetic or documentation only ·
✅ resolved — kept as a trace

The findings were recorded while the documentation was written; **none of them was repaired** in that
step. Each is a candidate for an issue of its own.

## 11.1 Risks

### R-01 🔴 A birth year that is not a number raises a `FormatException`

**Location:** `TProg.StarWarsDan.Ui/ViewModels/PersonListViewModel.cs` — `UpdatePersonCalculations`

The average birth year is computed with `double.Parse(p.BirthYear.Replace("BBY", ""))` over every
person whose birth year is not `unknown`. There is no `TryParse`, and the parse uses the current
culture. In the edit dialog the birth year is free text (`EditPersonDialogView.xaml`), and an empty text
becomes an empty string in `OnDialogResult`. Text such as `abc` or `19 ABY`, or an empty field, therefore raises a
`FormatException` in the callback of the dialog, after the value has already been written into the person. A
value with a decimal point such as `41.9BBY` does not raise but is read by the rules of the current culture; with
German regional settings the point is a group separator, so it reads as 419.

What the user then sees is not determined; it depends on how the framework reports an exception from the
dialog callback. The person keeps the bad value, so the next recomputation (the next "OK" on any person) raises again.

**Remedy:** `double.TryParse` with `CultureInfo.InvariantCulture`, skip values that do not parse, and validate the input in the dialog.

### R-02 🟠 An unknown gender counts as female

**Location:** `TProg.StarWarsDan.Data.Swapi/SwapiPersonProvider.cs` — `ConvertIntoPersonList`; `TProg.StarWarsDan.Domain/Gender.cs`

`Enum.TryParse(person.gender, true, out gender)` discards its result. A value that is not `female` or
`male` — such as `n/a`, `none`, `hermaphrodite` or a missing one — leaves the default, `Female` (value 0). The
ratio counts the person as female, and the dialog shows "weiblich".

**Remedy:** Check the result of `TryParse`; add an `Unknown` value or exclude such persons from the ratio.

### R-03 🟠 Only the first page of `people/` is read

**Location:** `TProg.StarWarsDan.Data.Swapi/SwapiPersonProvider.cs` — `GetAllPersons`; `JsonResponseMessage` — `next`

The `next` property is deserialised and never followed. If the SWAPI delivers its persons on more than
one page, the list and every key figure cover the first page only. The page size of the SWAPI is not recorded in the
repository.

**Remedy:** Follow `next` until it is `null`.

### R-04 🟠 Abandoned input reappears when the dialog is opened again

**Location:** `TProg.StarWarsDan.Ui/ViewModels/EditPersonDialogViewModel.cs` — `EditedPerson`

The values of the dialog are loaded from the person only when `EditedPerson` changes. Whoever types
values and chooses "Abbrechen" sees them again when opening the same person, although the person
holds the old values. Derived from the code; what the dialog base class of the framework does on cancel was not examined.

**Remedy:** Load the values from the person at every opening, or reset on cancel.

### R-05 🟠 Unreadable height and mass become 0, read by the current culture

**Location:** `TProg.StarWarsDan.Data.Swapi/SwapiPersonProvider.cs` — `ConvertIntoPersonList`

`double.TryParse(person.height, out …)` discards the result, so a value such as `unknown` becomes 0 and enters the average height. The parse also
uses the current culture, so a value with a thousands separator reads differently by regional
settings.

**Remedy:** `InvariantCulture` with `NumberStyles.Float | NumberStyles.AllowThousands`; carry "unknown" as `double?` instead of 0.

### R-06 🟠 The SWAPI address is fixed, and there is no timeout or retry

**Location:** `TProg.StarWarsDan.Data.Swapi/SwapiClient.cs` — constructor

The address is a literal; there is no configuration, no timeout of its own and no retry. If the SWAPI fails, the
application ends at start with a clear message, which is early but hard.

**Remedy:** Decide whether this is acceptable for a demonstration; otherwise take the address from configuration and set a timeout.

### R-07 🟠 Invalid input in the height field is not described

**Location:** `TProg.StarWarsDan.Ui/Views/EditPersonDialogView.xaml` — the height `TextBox`

The text box is bound to a `double?`. The code has no message for text that is not a number; what WPF and the framework do with it was not determined.

**Remedy:** Examine it on the running application and add a scenario or a validation.

### R-11 🟠 Start-up, error paths and the dialog result are not tested

**Location:** `TProg.StarWarsDan.Test` — nothing for `StarWarsDanBootstrapper`, `App`, `OnDialogResult`

See [10.3](10-quality-requirements.md#103-actual-test-coverage). The paths that produce the messages and exit codes of the
requirements, and the one that applies an edit, have no test.

**Remedy:** The steps listed in 10.3.

### R-12 🟡 A double click anywhere in the list opens the dialog

**Location:** `TProg.StarWarsDan.Ui/Views/PersonListView.xaml` — the `MouseDoubleClick` trigger; `PersonListViewModel` — `OnDialogResult`

The trigger sits on the list, so empty space counts as well. With no selection the dialog opens without a name, and "OK" does nothing
because `OnDialogResult` returns without a selected person.

**Remedy:** Open only when a person is selected, for example through `CanExecute`.

## 11.2 Debt in the Code

### R-08 🟡 `ShowDialogCommand` creates a new command at every access

**Location:** `TProg.StarWarsDan.Ui/ViewModels/PersonListViewModel.cs` — `ShowDialogCommand`

The getter is `=> new(...)`. Each binding evaluation builds a new `ShowModalDialogUiCommand`.

**Remedy:** A field or a property with an initialiser.

### R-09 🟡 `dialogService` is assigned and never used

**Location:** `TProg.StarWarsDan.Ui/ViewModels/PersonListViewModel.cs` — constructor

The field is imported and assigned; only the tests mock it.

**Remedy:** Remove the parameter and the field, or use it.

### R-10 🟡 Composition by name at runtime

**Location:** `TProg.StarWarsDan.App/StarWarsDanBootstrapper.cs` — `new MefContainer()`

The prefix `TProg` and the application folder decide what is found ([AD-14](09-architecture-decisions.md#ad-14--mef-finds-its-parts-by-the-prefix-tprog-in-the-application-folder)). A missing or renamed assembly appears only at start. A part whose import finds no export (for example `IPersonProvider` without `Data.Swapi`) fails in the `MefContainer` constructor (`MefInitialization.CheckMefConsistency`) with a `CompositionException` ("Importing Error. Exactly one export of type … expected"), in `App.OnStartup`, before `OnStarted` and outside its `try`/`catch`; what the user then sees is not determined. A missing framework service makes `GetExportedValue` throw instead of returning `null`, so the `?? throw new InvalidOperationException(…)` branches of the bootstrapper are practically never reached (framework issue tprog-framework#106).

**Remedy:** None needed for the size of the application.

### R-16 🟡 No code of this repository disposes the provider

**Location:** `TProg.StarWarsDan.Data.Swapi/SwapiPersonProvider.cs` — `Dispose`; `TProg.StarWarsDan.Ui/ViewModels/PersonListViewModel.cs` — `Dispose`

`PersonListViewModel` detaches from the provider but does not dispose it; the provider and its `HttpClient` are released only if the container does it at the end. The framework calls the container's `Dispose` (`BootstrapperBase.Stop()` runs `OnStopped()` and then `Dispose()`, which disposes the container); `MainWindowContext` does not dispose the main screen. Not examined: whether `CompositionContainer.Dispose` disposes the disposable parts it created.

**Remedy:** Confirm that the container disposes the parts it created, or dispose the provider where it is created.

## 11.3 Debt in Build and Documentation

### R-13 🟡 The README says only `Data.Swapi` must be exchanged

**Location:** `README.md` — section "Architekturhinweise"; `TProg.StarWarsDan.App/TProg.StarWarsDan.App.csproj`, `TProg.StarWarsDan.Test/TProg.StarWarsDan.Test.csproj`

Besides the project, two project references must follow, and the replacement assembly must lie in the
output folder under the prefix `TProg` ([AD-01](09-architecture-decisions.md#ad-01--data-access-sits-behind-ipersonprovider)). The README section is
the unchanged submission text and stays; this chapter records the difference.

**Remedy:** Leave the submission text; point to AD-01 from the documentation section.

### R-14 🟡 Typos in the unchanged README section

**Location:** `README.md` — section "Architekturhinweise" ("CLienten") and "Hinweise zum starten …"

Cosmetic. The section is kept byte for byte on purpose.

**Remedy:** None, as long as the section stays unchanged.

### R-15 🟠 The scenarios are not executed

**Location:** `Documentation/Requirements/` against `TProg.StarWarsDan.Test`

There is no Reqnroll, no binding and no id per scenario. A change of behaviour can leave a scenario
untrue without a test turning red. See the [test concept](../Testing/README.md).

**Remedy:** A project of its own, as a separate undertaking.

## 11.4 Strategic Risks

### S-01 The application depends on a third-party public service

`swapi.dev` is run by someone else. If it changes its format, its address or goes away, the application
does not start (`R-06`). The tests are independent of it, because they replace `ISwapiClient`.

### S-02 Binary packages live in the git history

The packages under `nuget/` grow the repository with every raise of a framework version, and the repository depends on the
framework's packages being built elsewhere ([AD-04](09-architecture-decisions.md#ad-04--the-framework-packages-come-from-the-nuget-folder-of-the-repository)).
