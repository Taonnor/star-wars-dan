# 2. Architecture Constraints

What is not up for negotiation, and what actually enforces it. The last column is the point of this
chapter: a constraint nobody enforces is a wish.

## 2.1 Technical Constraints

| ID | Constraint | Enforced by |
| --- | --- | --- |
| TC-01 | **The .NET version of the workspace** is the target of every project; the exact version is `TProgDotNetVersion` in `Directory.Build.props`. The WPF projects (`App`, `View`) and `Test`, which tests the views, append `-windows`; `Core`, `Mvvm`, `Data.Swapi` and their test projects stay platform neutral ([AD-17](09-architecture-decisions.md#ad-17--the-application-consists-of-app-core-mvvm-and-view)). | Compiler; the SDK is pinned in `global.json` ([AD-11](09-architecture-decisions.md#ad-11--the-net-version-is-defined-in-one-place)). |
| TC-02 | **Windows with WPF.** The application is a `WinExe`; `View` and the test project of the views target Windows as well. | Compiler; the CI runs on `windows-latest`. |
| TC-03 | **The framework packages `TProg.Framework.Core`, `Mvvm`, `Style` and `Wpf`** supply the MVVM base, the window shell, dialogs, style and error reporting; `TProg.Framework.Analyzers` is a build-time package, and `TProg.Framework.Testing` is used only by `Test`, the test project of the views. The versions are in the `.csproj` files. | `PackageReference`; the packages come from `nuget/` ([AD-04](09-architecture-decisions.md#ad-04--the-framework-packages-come-from-the-nuget-folder-of-the-repository)). |
| TC-04 | **Composition with MEF** (`System.ComponentModel.Composition`, referenced directly in `Mvvm` and `Data.Swapi`). The catalogue is built from the application folder by the name prefix `TProg`; every assembly with exports must carry that prefix and lie next to the executable. | Runtime. Nothing at build time checks it ([AD-14](09-architecture-decisions.md#ad-14--mef-finds-its-parts-by-the-prefix-tprog-in-the-application-folder), `R-10`). |
| TC-05 | **The only external system is the SWAPI** at `https://swapi.dev/api/`, read only, without authentication. | `SwapiClient` — the address is a literal in the constructor ([R-06](11-technical-risks-and-technical-debt.md#r-06--the-swapi-address-is-fixed-and-there-is-no-timeout-or-retry)). |
| TC-06 | **Test stack:** NUnit with NSubstitute ([AD-16](09-architecture-decisions.md#ad-16--test-doubles-come-from-nsubstitute)); the tests of the views run in the WPF application that `TProg.Framework.Testing` provides. | The `.csproj` files of the test projects. |
| TC-07 | Delivery is **framework dependent**: the .NET Desktop Runtime must be installed; the README names the download. | Runtime (apphost). |

## 2.2 Organisational Constraints

| ID | Constraint | Enforced by |
| --- | --- | --- |
| OC-01 | **The repository is public and carries the MIT licence.** | `LICENSE` file. |
| OC-02 | **CI builds and tests once a night on `main`**, in `Release`. A pull request starts nothing on GitHub; it is checked locally in `Debug` before the merge. | `.github/workflows/nightly.yml`, which calls `dotnet-desktop.yml` ([AD-08](09-architecture-decisions.md#ad-08--the-ci-builds-release-only)). |
| OC-03 | **A run that finds no test is a failure.** Test projects must be part of the solution. | Two guards in the workflow ([AD-05](09-architecture-decisions.md#ad-05--a-green-ci-run-must-mean-that-tests-ran-and-the-whitespace-is-checked)). |
| OC-04 | **The weekly security review is a copy of a template** that is maintained outside this repository and must not be changed. | Not enforced in this repository; the header comments say a differing copy is reported by a check outside it ([AD-09](09-architecture-decisions.md#ad-09--a-weekly-review-reports-vulnerable-packages)). |
| OC-05 | **No versioning and no release artefact:** no `<Version>`, no package, no publish step. | — |
| OC-06 | **The README section "Hinweise zur Abgabe" stays unchanged.** It is the original submission text and records decisions that are recorded nowhere else. The runtime version and its link are the exception: they follow `TProgDotNetVersion` ([AD-11](09-architecture-decisions.md#ad-11--the-net-version-is-defined-in-one-place)). | Convention; the documentation work did not touch it. |

## 2.3 Conventions

| ID | Convention | Enforced by |
| --- | --- | --- |
| CV-01 | **CRLF line endings** in the working tree; git stores text files with LF and checks them out with CRLF. | `.gitattributes` (`* text=auto eol=crlf`) and `end_of_line = crlf` in `.editorconfig` ([AD-13](09-architecture-decisions.md#ad-13--git-normalises-line-endings)). |
| CV-02 | **Code style follows `tprog-framework`.** | **The build:** `EnforceCodeStyleInBuild` and `TreatWarningsAsErrors` in `Directory.Build.props`, plus the `TPROG` rules of `TProg.Framework.Analyzers` in every project ([AD-10](09-architecture-decisions.md#ad-10--analyzers-and-warnings-as-errors-apply-to-every-project)). The CI additionally runs `dotnet format whitespace --verify-no-changes`. The `.editorconfig` is a byte-identical copy of the template (AD-10). `dotnet format whitespace` checks `charset` and the whitespace options even where they carry no severity; the other options without a severity remain review-only. |
| CV-03 | **The user interface is German**, numbers are formatted for `de-DE`. | Convention; the German texts are literals in the views ([AD-07](09-architecture-decisions.md#ad-07--the-user-interface-is-german)). |
| CV-04 | Workflow names carry no version number; the badge in the README depends on the file `nightly.yml`, which calls `dotnet-desktop.yml` by its file name. | Convention. |
| CV-05 | Comments in code, configuration and workflows are English. | Convention. |
