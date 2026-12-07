# 12. Glossary

## 12.1 Terms of the System

| Term | Meaning |
| --- | --- |
| SWAPI | The public Star Wars API at `swapi.dev`, the only data source. |
| Person | A character of the Star Wars universe with name, height, mass, birth year and gender (`Person`). |
| Key figures | The three values over the list: average height, average birth year, ratio female / male. |
| BBY | Suffix of a birth year in the SWAPI data. The expansion ("Before Battle of Yavin") is not explained in the repository. |
| Edit dialog | The modal dialog "Person bearbeiten" for height, birth year and gender. |
| Splash screen | The start screen that shows until the main window is drawn. |
| Data source | What provides the persons; behind `IPersonProvider`, today the SWAPI. |

## 12.2 Technical Terms

| Term | Meaning |
| --- | --- |
| MEF | Managed Extensibility Framework (`System.ComponentModel.Composition`); composes the parts through `[Export]` and `[ImportingConstructor]`. |
| Composition root | The place that wires the parts together: `App` with `StarWarsDanBootstrapper`. |
| `ErrorReporter` | A class of the framework that shows unhandled exceptions; used by `App` and the bootstrapper. |
| Dialog service | `IDialogService` of the framework, shows modal dialogs in the look of the application. |
| Behavior | An element of `Microsoft.Xaml.Behaviors` that connects an event of the view to a command without code-behind; here the double click. |
| `TProgDotNetVersion` | The property in `Directory.Build.props` that holds the .NET version. |
| `TPROG` rules | The diagnostics of `TProg.Framework.Analyzers`. |

## 12.3 Roles

| Role | Meaning |
| --- | --- |
| User | Whoever starts the application; the only user group. |
| Maintainer | The author of the repository. |
| Reviewer | Whoever assesses the workshop submission. |
