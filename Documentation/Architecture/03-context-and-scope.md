# 3. Context and Scope

## 3.1 Business Context

```mermaid
graph LR
    user["User"]
    app["star-wars-dan"]
    swapi["SWAPI<br/>(swapi.dev)"]

    user -- "double-clicks a person,<br/>edits values" --> app
    app -- "shows list and key figures" --> user
    app -- "reads people/" --> swapi
```

| Partner | Input to the application | Output of the application |
| --- | --- | --- |
| User | Double click on a person, typed height and birth year, a chosen gender, "OK" or "Abbrechen" | The list of names, three key figures, the edit dialog, error messages |
| SWAPI | The first page of the `people/` endpoint as JSON | A GET request; nothing is written back |

## 3.2 Technical Context

```mermaid
graph TB
    subgraph process["star-wars-dan.exe (one process)"]
        wpf["WPF user interface"]
        swc["SwapiClient<br/>(HttpClient)"]
    end
    swapi["https://swapi.dev/api/<br/>people/"]

    wpf --> swc
    swc -- "HTTPS GET, no authentication" --> swapi
```

| Interface | Direction | Technology | Notes |
| --- | --- | --- | --- |
| SWAPI | out | HTTPS GET with `HttpClient`, JSON read with `System.Text.Json` | One endpoint, `people/`; the base address is a literal in `SwapiClient`. A non-success status raises through `EnsureSuccessStatusCode`. |
| User interface | in / out | WPF window of the framework shell | The only way to operate the application. |

There is no other interface: no command line, no file the application reads or writes, no network
listener, no registry access.

## 3.3 Explicit Non-Goals

* **No persistence.** Edits live in the objects of the running process; the next start shows the
  original values again. The README states this as an assumption.
* **No write access to the SWAPI.**
* **No configuration** — neither the address of the data source nor any other value.
* **No search, sorting or filtering** of the list; the order is the one the SWAPI delivers.
* **No paging through the SWAPI.** Only the first page is read; this is a limitation, not a goal
  (`R-03`).
* **No productive operation.** The README calls the application a demonstration.
