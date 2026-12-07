# Architecture Documentation

The technical view of `star-wars-dan`, following the arc42 template: twelve chapters, one file each.
What a **user** expects is described separately, in German, under
[`Documentation/Requirements/`](../Requirements/README.md). That boundary is deliberate — no type
names there, no user expectations here. How the tests relate to the scenarios is in the
[test concept](../Testing/README.md).

## Chapters

| # | Chapter | Content |
| --- | --- | --- |
| 1 | [Introduction and Goals](01-introduction-and-goals.md) | What the application is for, its capabilities, its quality goals |
| 2 | [Architecture Constraints](02-architecture-constraints.md) | What is fixed — and what enforces it |
| 3 | [Context and Scope](03-context-and-scope.md) | The system boundary, the SWAPI, the explicit non-goals |
| 4 | [Solution Strategy](04-solution-strategy.md) | The fundamental choices and how each quality goal is reached |
| 5 | [Building Block View](05-building-block-view.md) | Projects and their types |
| 6 | [Runtime View](06-runtime-view.md) | Start and loading, editing, failure and shutdown |
| 7 | [Deployment View](07-deployment-view.md) | Build, delivery, the two workflows |
| 8 | [Cross-cutting Concepts](08-crosscutting-concepts.md) | Composition, error handling, threading, resources, user interface |
| 9 | [Architecture Decisions](09-architecture-decisions.md) | The decisions (`AD-xx`) with context, consequences and alternatives |
| 10 | [Quality Requirements](10-quality-requirements.md) | Quality tree, scenarios with an honest status, actual test coverage |
| 11 | [Technical Risks and Technical Debt](11-technical-risks-and-technical-debt.md) | Concrete findings, each with a location |
| 12 | [Glossary](12-glossary.md) | Terms of this system |

## Reading Paths

**New here?** → [1](01-introduction-and-goals.md) → [3](03-context-and-scope.md) →
[5](05-building-block-view.md). The two purposes in chapter 1 — a worked example, not a product —
decide how the findings in chapter 11 are weighted.

**Want to exchange the data source?** →
[AD-01](09-architecture-decisions.md#ad-01--data-access-sits-behind-ipersonprovider) and
[AD-14](09-architecture-decisions.md#ad-14--mef-finds-its-parts-by-the-prefix-tprog-in-the-application-folder):
the exchange touches more than one project.

**Going to change something?** → [5](05-building-block-view.md) → [6](06-runtime-view.md) →
[11](11-technical-risks-and-technical-debt.md).

**Looking for what to improve next?** → [10.3](10-quality-requirements.md#103-actual-test-coverage)
has ranked steps; [11](11-technical-risks-and-technical-debt.md) carries the findings with their
severity, `R-01` first.

## The Central Idea

A layered solution in which the user interface knows the data only through an interface, wired by name
at start.

```mermaid
graph TB
    app["App<br/>composition root"]
    ui["Ui<br/>view models and views"]
    swapi["Data.Swapi<br/>SWAPI connection"]
    dapi["Data.Api<br/>IPersonProvider"]
    dom["Domain<br/>Person, Gender"]
    ext["SWAPI"]

    app --> ui
    app --> swapi
    app --> dapi
    ui --> dapi
    ui --> dom
    swapi --> dapi
    dapi --> dom
    swapi --> ext
```

The compiler holds the direction of these arrows. What it does not hold is the discovery: MEF finds
`Data.Swapi` by the name prefix at run time, which is why `App` references the project although the code does
not use its types.

## Status and Method

This documentation was **reconstructed from the source, the project files, the workflows, the README
and the repository history** in December 2026. It describes the system **as it is**, not as it was meant to
be, and changed no code.

* **Contradictions are recorded, not smoothed.** Where the README says something the code does not,
  chapter 11 holds the entry and the README stays as it is (`R-13`).
* **Behaviour that arose by accident is recorded as it is.** The requirements mark it
  `@wie-implementiert`; the findings are not repaired here.
* **The decisions in [chapter 9](09-architecture-decisions.md) are inferred** from the structure they
  produced. Where the reason is not in the repository, the entry says "not recorded".
* **What is not determined says so.** The behaviour of the framework in a few places — the fate of an
  exception in a dialog callback, the validation of the height field — was not examined.

The purpose in chapter 1, that the repository shows the workspace standard, did **not** come from the
code. It is the maintainer's intent as recorded in issue
[#8](https://github.com/Taonnor/star-wars-dan/issues/8).
