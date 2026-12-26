# Proposed architecture

- Author: claude-opus-5-6 / 53e41de4-447a-418f-b9e7-5c856de65e0d
- Compare with the observed and intended diagrams in `architecture.md`. Edge and rule numbers (E1, I1) are
  defined there, and task numbers in `recommendations.md`.

**The accepted findings change no dependency between shipped packages.** They change who owns what inside
them. Every possible package change waits for a vote in `../rfc/rfc.md`.

## Packages (proposed)

```mermaid
graph TD
  subgraph repo["this repository"]
    Core["TimeWarp.Terminal"]
    Layout["TimeWarp.Terminal.Layout"]
    Dev["tools/dev-cli<br/>build, samples, and tests only"]
  end
  Builder["TimeWarp.Builder"]
  Flexbox["TimeWarp.Flexbox"]
  DevCli["TimeWarp.Nuru.DevCli<br/>also owns the release steps"]

  Layout --> Core
  Dev --> Core
  Dev -->|"T8, T27"| DevCli
  Core -.->|"decision 1"| Flexbox
  Layout -.->|"decision 2"| Flexbox
  Core -.->|"decision 3"| Builder
  Layout -.->|"decisions 2 and 3, T36"| Builder
```

Solid: stays. Dotted: exists today, and the named decision keeps or removes it. The edges that no finding
touches are left out: tests, samples, and the packages that depend on Core.

| Edge | Today | Proposed |
|------|-------|----------|
| E1 Layout to Core | project reference | stays, unless decision 2 merges or retires Layout |
| E2 Core opens its internals to Layout | `InternalsVisibleTo` | removed by T35, which waits for decision 2 |
| E3 Core to Builder | package reference | decision 3 |
| E4 Core to Flexbox | package reference | decision 1 |
| E5 Layout to Flexbox | package reference | decision 2 |
| E6 Layout uses `IBuilder<T>` without declaring it | reached through Core | declared by T36, or removed by decision 2 or 3 |
| E14 dev CLI to DevCli | reference, plus local copies of the release steps | reference only |

## Ownership inside the packages (proposed)

```mermaid
graph TD
  subgraph core["TimeWarp.Terminal"]
    Facade["Terminal<br/>owns the current terminal and Use(ITerminal)"]
    Contract["ITerminal<br/>supplies the IConsole write bridges"]
    Real["TimeWarpTerminal<br/>owns size fallbacks and capability rules"]
    Double["TestTerminal<br/>the only test double"]
    Widgets["Table, Panel, Rule<br/>measure themselves"]
    Writer["one internal line writer"]
    Style["WithStyle<br/>owns color and reset"]
    Text["AnsiStringUtils and UnicodeWidth<br/>own wrapping, truncation, and width"]
  end
  Engine["Layout engine<br/>places boxes only"]

  Facade --> Contract
  Real --> Contract
  Double --> Contract
  Facade -->|"default terminal"| Real
  Facade --> Widgets
  Facade --> Writer
  Widgets --> Text
  Writer --> Style
  Engine -->|"measuring contract, T35"| Widgets
```

| Responsibility | Today | Proposed | Task |
|----------------|-------|----------|------|
| Which terminal is current | `Terminal` and `TestTerminalContext`, which call each other | `Terminal` | T18 |
| Fallback for a missing window size | only `WriteTable`, for width | `TimeWarpTerminal` | T3 |
| Color and link rules | read directly from the environment | one function with a table test | T20 |
| `IConsole` write bridges | every implementer | `ITerminal` | T12 |
| Color, then reset | `WithStyle`, four widget writers, and six text writers | `WithStyle`, one line writer, and one text helper | T5, T13 |
| Truncating to a width | private to `Table`, rewritten in ganda | `AnsiStringUtils` | T19 |
| Width of a character | range checks written by hand | a table generated from Unicode data | T11 |
| What a column may do | three settings that can contradict each other | one role, plus `ColumnDrop` | T16 |
| Smallest, natural, and exact widget width | guessed by Layout in `WidgetMeasure` | the widget itself | T35, waits for decision 2 |
| Release steps | copied into this repository | `TimeWarp.Nuru.DevCli` | T8, T27 |

## Rules and their checks

| Rule | Status | Check |
|------|--------|-------|
| I1: Core must not reference Layout | holds today | proposed: a `PackageConformance.Check` test. No task, because the rule already holds |
| I3: Table's natural width is measured once and shared through internals | changes with T35 | shared through the measuring contract instead of internals |
| Production types do not name test types | new, written down by T18 | a test in T18 |
| Every widget draws exactly the width it is given | new | the width-range test that T1 starts and T2, T33, and T35 extend |
| Which dependencies Core may take | still an evidence gap | after decisions 1 to 3, a Design region on the project |

I2, the rule that Flexbox solves table widths, stays in force unless decision 1 changes it. I4 to I8 do not
change.

Status: complete
