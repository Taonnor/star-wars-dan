# 7. Deployment View

## 7.1 Build and Delivery

The repository builds one executable, `TProg.StarWarsDan.App` (`WinExe`). There is no installer, no
publish step, no package and no release artefact (`OC-05`). The application runs from the build
output of a clone.

| Step | Where | Notes |
| --- | --- | --- |
| Restore | `dotnet restore` | Sources are `nuget.org` and the `nuget/` folder, nothing else (`NuGet.config` clears all others). |
| Whitespace check | `dotnet format whitespace TProg.StarWarsDan.sln --verify-no-changes` | Also part of the CI. |
| Build | `dotnet build -c Debug --no-restore` locally, `-c Release` in the CI | |
| Test | `dotnet test -c Debug --no-build` locally | The CI adds `RunConfiguration.TreatNoTestsAsError=true`. |

The commands are in the README, section "Bauen und Testen".

## 7.2 Runtime Layout

All assemblies lie in one folder next to the executable. This is not incidental: MEF builds its
catalogue from the application folder by the name prefix `TProg`, so `TProg.StarWarsDan.Data.Swapi.dll`
must be there and must keep the prefix ([AD-14](09-architecture-decisions.md#ad-14--mef-finds-its-parts-by-the-prefix-tprog-in-the-application-folder)).
That is why `App` references `Data.Swapi` and `View` although it does not use a type of them: the reference puts
their assemblies, and `Mvvm` and `Core` with them, next to the executable.

The folder must hold no assembly of an older state. If DLLs of projects that
[AD-17](09-architecture-decisions.md#ad-17--the-application-consists-of-app-core-mvvm-and-view) removed are still in
`bin`, MEF loads them as well, and the application shows an error at start. After a change of the
project structure `bin` and `obj` are therefore emptied.

## 7.3 Target Platforms

Windows with the .NET Desktop Runtime of the workspace version. A machine without the SDK installs the
runtime; the README links the download.

## 7.4 Build Pipeline

Three workflows in `.github/workflows/`; none of them starts on a pull request or a push:

| Workflow | Trigger | What it does |
| --- | --- | --- |
| `nightly.yml` (name `Nightly`) | Every night at 02:00 UTC and manually | Skips a night without a new commit on `main` since the last green night, otherwise calls `dotnet-desktop.yml`; opens an issue with the label `dringend` when it is red. |
| `dotnet-desktop.yml` (name `.NET Desktop`) | Called by `nightly.yml` | On `windows-latest` with read-only permissions: checkout, SDK setup, the check that every test project is in the solution, restore, whitespace check, build in `Release`, test in `Release` without a rebuild and with `TreatNoTestsAsError`. |
| `sicherheits-nachschau.yml` (name `Security review`) | Mondays at 06:00 UTC and manually | Restores with the package audit switched off, then runs `.github/scripts/sicherheit-faellig.ps1`, which lists vulnerable packages including transitive ones; one issue with the label `dringend` per package and version, with protection against a duplicate while one is open. The same script then lists deprecated direct packages; one issue with the label `technische-schuld` per package, unless one is open or was closed as not planned. The job may write issues and nothing else. A 20-minute timeout makes a hang a red run, never a finding. |

A pull request is checked locally before the merge, by a script of the workspace tooling: `Debug`, in a fresh clone
with an empty package folder, with the tests of the affected projects; the rest shows in the nightly run.

See [AD-05](09-architecture-decisions.md#ad-05--a-green-ci-run-must-mean-that-tests-ran-and-the-whitespace-is-checked),
[AD-08](09-architecture-decisions.md#ad-08--the-ci-builds-release-only) and
[AD-09](09-architecture-decisions.md#ad-09--a-weekly-review-reports-vulnerable-packages).
