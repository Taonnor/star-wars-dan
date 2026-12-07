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
That is why `App` references `Data.Swapi` although it does not use a type of it.

## 7.3 Target Platforms

Windows with the .NET Desktop Runtime of the workspace version. A machine without the SDK installs the
runtime; the README links the download.

## 7.4 Build Pipeline

Two workflows in `.github/workflows/`:

| Workflow | Trigger | What it does |
| --- | --- | --- |
| `dotnet-desktop.yml` (name `.NET Desktop`) | Push to `main` and pull requests to `main`, except changes to Markdown alone | On `windows-latest` with read-only permissions: checkout, SDK setup, the check that every test project is in the solution, restore, whitespace check, build in `Release`, test in `Release` without a rebuild and with `TreatNoTestsAsError`. A newer push to a pull request cancels the run in progress; every other run has a group of its own, so a run on `main` is never cancelled. |
| `sicherheits-nachschau.yml` (name `Security review`) | Mondays at 06:00 UTC and manually | Restores with the package audit switched off, then runs `.github/scripts/sicherheit-faellig.ps1`, which lists vulnerable packages including transitive ones; one issue with the label `dringend` per package and version, with protection against a duplicate while one is open. Only this job may write issues. A 20-minute timeout makes a hang a red run, never a finding. |

See [AD-05](09-architecture-decisions.md#ad-05--a-green-ci-run-must-mean-that-tests-ran-and-the-whitespace-is-checked),
[AD-08](09-architecture-decisions.md#ad-08--the-ci-builds-release-only) and
[AD-09](09-architecture-decisions.md#ad-09--a-weekly-review-reports-vulnerable-packages).
