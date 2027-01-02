# 9. Architecture Decisions

The decisions below were **reconstructed from the code, the project files, the README and the
repository history**. They record the reasoning the structure embodies; they are not minutes of a
meeting. Where the reasoning could not be recovered from the repository, that is stated as "not
recorded" instead of invented.

---

## AD-01 — Data access sits behind `IPersonProvider`

**Status:** in effect, with a limit (see Consequences) · **Affects:** `Core`, `Data.Swapi`, `Mvvm`, `View`, `App`

**Context.** The README, section "Architekturhinweise", says that exchanging the API means exchanging
the project `TProg.StarWarsDan.Data.Swapi`, for example against a database implementation. The
original reasoning (the specification of the workshop task) is not in the repository.

**Decision.** The user interface depends on `IPersonProvider` and `Person` in
`Core`, never on `Data.Swapi`. The SWAPI implementation is exported with MEF as `IPersonProvider`.

**Consequences.**

* `View` and `Mvvm` have no project reference to `Data.Swapi`; the compiler holds that line.
* The exchange is **not** limited to one project: `App.csproj` references `Data.Swapi` so that the
  assembly lands next to the executable ([AD-14](#ad-14--mef-finds-its-parts-by-the-prefix-tprog-in-the-application-folder)),
  and `Data.Swapi.Test.csproj` references it for `SwapiPersonProviderTests`. The README's sentence "only the
  project must be exchanged" is therefore incomplete (`R-13`).
* The interface carries `LoadAsync` and an event; `PersonsChanged` is `Action`, not an `EventHandler`.

**Alternatives considered.** Not recorded. Reconstructed, not found in the repository: the user interface referencing
`Data.Swapi` directly would tie the user interface to the source the README calls exchangeable.

---

## AD-02 — The edit dialog opens with a double click, not a click

**Status:** in effect · **Affects:** `PersonListView`

**Context.** The specification asked for a modal dialog on a click on a person. The README, section
"Abweichungen von der Spezifikation", records the deviation.

**Decision.** The dialog opens on `MouseDoubleClick` of the list, bound through behaviors to
`ShowDialogCommand`. The README's reason: the operation is more intuitive.

**Consequences.**

* A single click only selects, which is also what the dialog needs to know whom to edit.
* The trigger is the list as a whole: a double click on empty space of the list opens the dialog too,
  with whatever is selected (`R-12`).

**Alternatives considered.** The click of the specification, rejected for the stated reason.

---

## AD-03 — Edits are kept for the run of the program only

**Status:** in effect · **Affects:** `Person`, `PersonListViewModel`

**Context.** The README, section "Annahmen", reads the "temporary backup" of the specification as a
backup that exists only for the duration of the program run.

**Decision.** Edits are written into the `Person` objects in memory. Nothing is persisted and nothing
is written back to the SWAPI.

**Consequences.**

* No storage, no migration, no failure mode of persistence.
* Every start shows the original values again.

**Alternatives considered.** Persisting to a file or writing back; not recorded, and the README
presents the reading as an assumption of the author.

---

## AD-04 — The framework packages come from the `nuget/` folder of the repository

**Status:** in effect · **Affects:** every project, the CI

**Context.** The framework has no published feed. The repository is a public workshop example that
strangers clone.

**Decision.** The `.nupkg` and `.snupkg` files of the framework packages are checked in under
`nuget/`. `NuGet.config` clears all sources and then names `nuget.org` and the relative folder
`nuget`, resolved against the location of the file.

**Consequences.**

* A clone restores on any machine without setup (comment in `NuGet.config`).
* Binary files live in git history, and raising a framework version means exchanging them (`S-02`).
* No machine-wide configuration is needed.

**Alternatives considered.** Fixed `HintPath` entries into the build output of a neighbouring
repository, and a machine-local source — both rejected by the workspace rule for packages; the
repository's own reasoning for the first is not recorded beyond the `NuGet.config` comment.

---

## AD-05 — A green CI run must mean that tests ran, and the whitespace is checked

**Status:** in effect · **Affects:** `.github/workflows/dotnet-desktop.yml`, the `.csproj` files of the test projects

**Context.** A test project that is not part of the solution never runs, and `dotnet test` then reports
success. The workflow comment states that `TreatNoTestsAsError` does not catch this case, because no
test run happens at all.

**Decision.** Three measures: a workflow step that fails if a project with `IsTestProject` is not in
the solution (and if there is none); `RunConfiguration.TreatNoTestsAsError=true` on the test step,
which catches a run that yields zero tests; and an explicit `<IsTestProject>true</IsTestProject>` in
every test project. Whitespace is checked with `dotnet format whitespace --verify-no-changes`.

**Consequences.**

* An empty or skipped suite turns the run red.
* A new test project must declare `IsTestProject` and be added to the solution.
* The check step is PowerShell inside the workflow, which has to be maintained.

**Alternatives considered.** Relying on `TreatNoTestsAsError` alone, rejected for the reason above.
The framework uses the same measures.

---

## AD-06 — The behaviors package comes transitively through the framework

**Status:** in effect · **Affects:** `View.csproj`

**Context.** `PersonListView.xaml` uses `Microsoft.Xaml.Behaviors` directly. A direct package
reference to it existed and made every raise of that package in the framework break the restore here
until someone changed the line (the commit message names the NU1605 coupling).

**Decision.** The direct reference was removed; `TProg.Framework.Wpf` brings the package. The version
of the framework flows through.

**Consequences.**

* No second place to update; the version follows the framework.
* The usual rule "declare what you use directly" is deliberately not followed. `View` depends on a
  transitive package, so a framework that stopped bringing it would break the build.

**Alternatives considered.** A direct reference, rejected for the coupling above. The commit also
notes a restore from an empty package cache as verified.

---

## AD-07 — The user interface is German

**Status:** in effect · **Affects:** the views, the dialog title, the error texts

**Context.** The first version showed English texts and the enum names. A user would otherwise see an
English application next to a German one (issue
[#18](https://github.com/Taonnor/star-wars-dan/issues/18)).

**Decision.** Titles, labels, key figures and error messages are German literals. Numbers are formatted
with `Language="de-DE"` in the two views that show numbers (`PersonListView`, `EditPersonDialogView`); `MainScreenView` sets none. The gender is translated for display only. Errors are reported
through the `ErrorReporter` of the framework.

**Consequences.**

* German decimal comma regardless of the machine's regional settings in the two views.
* Values that come from the SWAPI stay as they are.
* Error messages are literals in the bootstrapper. Whether all error dialogs should move to the dialog
  service's message function was left open in the issue; today the reporter and a `MessageBox` at
  shutdown are used.
* Height, mass and birth year from the SWAPI are read independently of the regional settings; only their display is German.

**Alternatives considered.** Resource files for localisation: not recorded.

---

## AD-08 — The CI builds Release only

**Status:** in effect; since 2026-12-21 the CI is only the nightly run on `main` (AD-38 and AD-46 of `tprog-framework`) · **Affects:** `.github/workflows/dotnet-desktop.yml`, `.github/workflows/nightly.yml`

**Context.** The Actions quota of private repositories is scarce; a Debug and Release matrix doubled
each run on Windows. The rule comes from the workspace kit.

**Decision.** The CI builds and tests `Release` only, once a night on `main`. No workflow starts on a
pull request or a push; a pull request is checked locally in `Debug` before the merge
([chapter 7, section 7.4](07-deployment-view.md#74-build-pipeline)).

**Consequences.**

* A Debug-only failure is found locally, not in the CI.
* A break in a test the change was not seen to affect, or only in `Release`, shows in the nightly run,
  after the merge. This gap is accepted on purpose.
* A pull request shows no check on GitHub.
* This repository is public, so the quota reason is weaker here than the origin of the rule; it stays
  aligned with the other repositories.

**Alternatives considered.** The Debug and Release matrix, rejected for the quota. A build of every pull
request on GitHub, given up on 2026-12-21: the maintainer wants only nightly builds there.

---

## AD-09 — A weekly review reports vulnerable packages

**Status:** in effect · **Affects:** `.github/workflows/sicherheits-nachschau.yml`, `.github/scripts/`

**Context.** The restore of the CI audits packages, but only when someone pushes. A vulnerability that
becomes known later would stay unnoticed in a repository without commits. The reasoning is that of AD-32
in `tprog-framework`.

**Decision.** A scheduled workflow (Mondays) lists vulnerable packages, including transitive ones, and
opens one issue with the label `dringend` per package and version. It restores with the audit
switched off, because `TreatWarningsAsErrors` would otherwise stop the restore before the script
reports. It is a review, not a gate: it blocks nothing.

**Consequences.**

* A late finding becomes an issue, as long as the workflow is active. In a public repository GitHub disables
  scheduled workflows, the nightly run included, after 60 days without activity. From then on the review reports
  nothing until someone enables it again (`gh workflow enable`); that an ordinary commit brings it back is not
  documented.
* The file is a copy of a template and must not change here.
* The job may write issues and nothing else. It is not the only one: the nightly run may as well, to report a red
  night.

**Alternatives considered.** A blocking check in the CI, rejected because it sees a vulnerability only
at a push.

---

## AD-10 — Analyzers and warnings as errors apply to every project

**Status:** in effect; `.editorconfig` as a copy since 2027-01-01 ([#39](https://github.com/Taonnor/star-wars-dan/issues/39)) · **Affects:** `Directory.Build.props`, `.editorconfig`

**Context.** The code rules of the framework ran as scripts in the workspace, weekly and after editing.
The `.editorconfig` was a version of its own and had drifted from the template unnoticed: it set `this.` on fields to
`silent` and did not demand a byte order mark.

**Decision.** `Directory.Build.props` sets `EnforceCodeStyleInBuild` and `TreatWarningsAsErrors` and
references `TProg.Framework.Analyzers` once, with `PrivateAssets=all`, so that it applies to every project,
including those without a reference to the framework. The `.editorconfig` is a byte-identical copy of the one in
`tprog-framework`.

**Consequences.**

* Every violation of a `TPROG` rule or of a `:warning` rule of the `.editorconfig` fails the build.
* A framework package raise that brings new rules can break this build until the code follows.
* The `.editorconfig` is copied again when the template changes, never edited here. No check compares the two.
* `dotnet format whitespace` checks `charset` and the whitespace options even where they carry no severity. The other
  options without a severity stay review-only.

**Alternatives considered.** Scripts outside the build, replaced by this decision. An `.editorconfig` of its own —
rejected: it had drifted without anyone noticing.

---

## AD-11 — The .NET version is defined in one place

**Status:** in effect · **Affects:** every project

**Context.** The repository belongs to a workspace with one .NET version.

**Decision.** `TProgDotNetVersion` in `Directory.Build.props` is the single definition; each project
derives its target framework from it and adds `-windows` where it needs WPF. The SDK is pinned in
`global.json`. The comment in `Directory.Build.props` names the places that follow: the CI
`dotnet-version`, `global.json` and the runtime named in the README.

**Consequences.**

* A version change touches a short, named list.
* The documentation names the property, not the number.
* The places that follow are literals: the CI `dotnet-version`, `global.json` and the runtime in the
  README do not read the property. Only the comment in `Directory.Build.props` reminds of them; a
  change that forgets one is not caught by the build.

**Alternatives considered.** A version per project, not recorded as rejected but replaced by this
decision.

---

## AD-12 — Projects are layered by direction of dependency

**Status:** superseded by [AD-17](#ad-17--the-application-consists-of-app-core-mvvm-and-view) · **Affects:** the solution

**Context.** The README describes the separation of the data access; the layering beyond it is not
described.

**Decision.** `Domain` has no references; `Data.Api` references `Domain`; `Data.Swapi` references
`Data.Api`; `Ui` references `Data.Api` and `Domain`; `App` references `Data.Api`, `Data.Swapi` and `Ui`;
`Test` references `App`, `Data.Swapi` and `Ui`.

**Consequences.**

* The compiler enforces the direction through the project references.
* `Domain`, `Data.Api` and `Data.Swapi` are platform neutral; WPF stays in `App` and `Ui`.
* The cost: a production project per layer for one window and one dialog, and `App` is not free of
  `Data.Swapi` ([AD-01](#ad-01--data-access-sits-behind-ipersonprovider), `R-13`).

**Alternatives considered.** Not recorded. Reconstructed, not found in the repository: one project with
folders would lose the boundary the compiler holds.

---

## AD-13 — Git normalises line endings

**Status:** in effect · **Affects:** the whole repository

**Context.** The repository used to store text files byte for byte with CRLF (`* -text`). With
`core.autocrlf=true`, the usual setting on Windows, any tool that wrote a file back with LF — `sed`,
`awk`, an editor — turned every line into a change, and the diff showed the whole file.

**Decision.** `* text=auto eol=crlf` in `.gitattributes`, and `end_of_line = crlf` in `.editorconfig`.
Git stores text files with LF and checks them out with CRLF on every machine; binary files are
detected and left alone. All blobs were renormalised once, in a commit that changes nothing else but
`.gitattributes`.

**Consequences.**

* Diffs show only the lines that changed, whatever line endings the editing tool writes.
* A `.cs` file written with LF is still reported by `dotnet format whitespace --verify-no-changes`
  until it is formatted or checked out again; CI always checks out CRLF.
* A branch that started before the renormalisation merges or rebases cleanly only with
  `-X renormalize`.
* A file with a lone carriage return inside a line is not normalised; git treats it as binary.
* A shell script needs LF also in the working tree. The repository has none today; one added later
  needs `*.sh text eol=lf` below the `*` line.

**Alternatives considered.** Keeping `* -text` — rejected: every tool that writes LF produces a
whole-file diff. `* text=auto` without `eol=crlf` — rejected: the line endings of the working tree
would depend on each machine's `core.autocrlf`.

---

## AD-14 — MEF finds its parts by the prefix `TProg` in the application folder

**Status:** in effect · **Affects:** `StarWarsDanBootstrapper`, `App.csproj`

**Context.** The bootstrapper builds a `MefContainer`. The default of the container is the assembly
prefix `TProg`; the catalogue holds every `TProg.*.dll` in the application folder
(`MefInitialization.GetAssemblyCatalog`). Since version 3.1.1 of the core package the
catalogue is built from the application folder, not from the working directory, so a start through a
shortcut with another "start in" folder still finds its parts (commit message of the package raise).

**Decision.** The default constructor is used; every assembly with exports carries the prefix `TProg` and lies
next to the executable.

**Consequences.**

* No registration code.
* Discovery is a runtime matter: a renamed assembly without the prefix, or one that is missing from the
  output, shows up only at start. A part whose import finds no export fails in the `MefContainer`
  constructor with a `CompositionException` (`MefInitialization.CheckMefConsistency`), before
  `OnStarted` and outside its `try`/`catch` (`R-10`).
* A file with the prefix that cannot be read as an assembly ends the start the same way, with its path in the
  message.
* It forces the direct references of `App` to `Data.Swapi` ([AD-01](#ad-01--data-access-sits-behind-ipersonprovider))
  and to `View`, although `App` uses no type of them.
* An assembly of an older state that is still in the output folder is found as well and can end the start with an error.

**Alternatives considered.** Not recorded. Reconstructed, not found in the repository: the constructor
`MefContainer(assemblyPrefix)` of the framework takes a prefix of one's own; it would narrow the catalogue,
but the application folder would still decide what is found.

---

## AD-15 — The list takes its look from the framework

**Status:** in effect since 2026-12-30 (decision of the maintainer, [#45](https://github.com/Taonnor/star-wars-dan/issues/45)) · **Affects:** `PersonListView` · **Follows from:** `LIS-15`, [PB-01](../Product/gruende.md#pb-01-workshop-beispiel)

**Context.** The person list was a `ListView` with styles of its own for the list and its rows, from a time when the
framework had no style for lists. That style showed no keyboard focus: the tab key landed on a row, and only the
black default frame of WPF marked it, on a dark ground. The framework has since brought a style for `ListBox` with
hover, selection and a focus ring.

**Decision.** The list is a `ListBox` without a style of its own and takes the implicit style of
`TProg.Framework.Style`. `StarWarsDanListViewStyles.xaml` is gone.

**Consequences.**

* The keyboard focus is visible, and the list looks like the lists of the other applications on the framework.
* The greys of hover and selection and the spacing of the rows come from the framework and change with it.
* A list with columns would need a `ListView` again, and with it a style of its own or one in the framework.

**Alternatives considered.** Keeping the `ListView` and adding a focus ring to its own style — rejected: it would
repeat what the framework offers, and an example application should show how to use it.

---

## AD-16 — Test doubles come from NSubstitute

**Status:** in effect since 2027-01-01 (decision of the maintainer, [#39](https://github.com/Taonnor/star-wars-dan/issues/39)) · **Affects:** the test projects · **Follows from:** [PB-01](../Product/gruende.md#pb-01-workshop-beispiel)

**Context.** The tests used Moq, as the framework once did. The framework has since moved to NSubstitute, so this example
showed something else than the template it is built on.

**Decision.** NSubstitute, together with its analyzers, as in the framework. Moq is gone.

**Consequences.**

* The analyzers report a wrongly used test double at build time; without them it would silently check nothing.
* A test states the calls it expects with `Received()`.
* The test packages follow the versions of the framework; a raise there has to be repeated here by hand, and nothing reports a
  difference.

**Alternatives considered.** Keeping Moq — rejected: an example repository should show what the template shows. Both side by
side — rejected: two ways to write the same test.

---

## AD-17 — The application consists of App, Core, Mvvm and View

**Status:** in effect since 2027-01-01 (decision of the maintainer, [#41](https://github.com/Taonnor/star-wars-dan/issues/41)); supersedes [AD-12](#ad-12--projects-are-layered-by-direction-of-dependency) · **Affects:** the solution · **Follows from:** [PB-01](../Product/gruende.md#pb-01-workshop-beispiel)

**Context.** The view models were in `App` and `Ui`, next to their views and in projects that target Windows. The
compiler did not keep a view model from using WPF; the analyzers reported only its threading types, and its tests needed
Windows. The framework has since set one structure for every
application (AD-62 of `tprog-framework`), and an example application should show it.

**Decision.** `App` references `View`, `View` references `Mvvm`, `Mvvm` references `Core`; `Core` references nothing. `Core`
takes over `Domain` and `Data.Api`, `Mvvm` the view models and `View` the views of `App` and `Ui`. `Data.Swapi` stays a
project of its own, because the source is meant to be exchangeable
([AD-01](#ad-01--data-access-sits-behind-ipersonprovider)); it references `Core`, and `App` references it. `App`, `Core`,
`Mvvm` and `View` share the root namespace `TProg.StarWarsDan`. `Mvvm` and `Data.Swapi` each have a test project without WPF;
`Test` holds the tests of the views.

**Consequences.**

* The compiler enforces the direction, and a view model cannot use WPF: `Core`, `Mvvm` and `Data.Swapi` are platform
  neutral.
* The root namespace is part of the contract. The framework assigns `N.ViewModels.XViewModel` to `N.Views.XView` by full
  name; with a namespace per project it would find no view, and the application would not start.
* `Person` and `Gender` are in `Core/Api/`, because `IPersonProvider` names them in its signature.
* The view models stay `internal`. `Mvvm` opens them to `App`, which starts the chain with `MainScreenViewModel`, and to
  the tests.
* Whoever exchanges the source exchanges `Data.Swapi` and its test project and leaves the other tests alone.
* The list of test packages is repeated in the project file of every test project.

**Alternatives considered.** Leaving the structure as it was — rejected: the example would show something else than the
framework asks for. Moving `Data.Swapi` into `Core` — rejected: the seam the README names would be gone. One test project
without WPF for `Mvvm` and `Data.Swapi` together — rejected: exchanging the source would then touch the tests of the view
models.

---

## AD-18 — The views bind to view models and components, never to a `Person`

**Status:** in effect since 2027-01-02 (decision of the maintainer, [#40](https://github.com/Taonnor/star-wars-dan/issues/40)) · **Affects:** `Mvvm`, `View`, `Core` · **Follows from:** [PB-01](../Product/gruende.md#pb-01-workshop-beispiel)

**Context.** The list and the edit dialog read properties of `Person` through a binding path. `Person` is a plain class
without `INotifyPropertyChanged`, and WPF keeps such a source alive through the binding. `PersonListViewModel` also
calculated the key figures itself, although a view model should only translate.

**Decision.** What a view reads through a path derives from `ViewModelBase`. The list shows a `PersonComponent` per person,
behind `IPersonComponent`; the edit dialog gets name and mass from its own view model. `Person` stays a plain class in
`Core`. `PersonKeyFigures` in `Core` calculates the key figures.

**Consequences.**

* `Core` still knows neither WPF nor the framework.
* There is exactly one component per person for as long as the list lives. "OK" writes into the same `Person` as before,
  and abandoned input still appears again (`R-04`).
* The component holds no resource and subscribes to nothing, so nobody has to dispose it.
* A wrong path in the XAML stays silent at build time. The view tests check the names in the list and name and mass in the
  dialog.
* A property the list is to show in future has to be added to `IPersonComponent`.

**Alternatives considered.** A component for the dialog as well — rejected: it would repeat what the view model of the
dialog already offers. `Person` with `INotifyPropertyChanged` of its own — rejected: `ViewModelBase` supplies it once, and
`Core` must not know `TProg.Framework.Mvvm`. Plain names in the list — rejected: with equal names the selection would be
ambiguous.
