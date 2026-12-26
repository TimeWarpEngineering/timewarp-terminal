# Architecture: observed and intended

Paths are relative to the source checkout at `eb0ee81da`. This file holds only the observed and
intended diagrams. The proposed diagram belongs to `proposed-architecture.md`.

## Observed

```mermaid
graph TD
  subgraph repo["this repository"]
    Core["TimeWarp.Terminal"]
    Layout["TimeWarp.Terminal.Layout"]
    Tests["tests/*.cs (54 runfiles)"]
    Samples["samples/*.cs (6 runfiles)"]
    Dev["tools/dev-cli/dev.cs"]
  end
  Builder["TimeWarp.Builder"]
  Flexbox["TimeWarp.Flexbox"]
  Jaribu["TimeWarp.Jaribu"]
  Amuru["TimeWarp.Amuru"]
  AmuruTools["TimeWarp.Amuru.Tools"]
  Nuru["TimeWarp.Nuru"]
  DevCli["TimeWarp.Nuru.DevCli"]

  Layout -->|E1| Core
  Core -.->|"E2 internals visible to"| Layout
  Core -->|E3| Builder
  Core -->|E4| Flexbox
  Layout -->|E5| Flexbox
  Layout -.->|"E6 type use, no direct reference"| Builder
  Tests -->|E7| Core
  Tests -->|E8| Layout
  Tests -->|E9| Jaribu
  Tests -->|E10| Amuru
  Tests -->|E10| AmuruTools
  Samples -->|E11| Core
  Samples -->|E12| Layout
  Dev -->|E13| Core
  Dev -->|E14| Amuru
  Dev -->|E14| AmuruTools
  Dev -->|E14| Nuru
  Dev -->|E14| DevCli
  Amuru ==>|E15| Core
  Nuru ==>|E15| Core
  Jaribu ==>|E15| Core
```

Solid: a reference in this repository. Dotted: visibility or type use. Thick: a dependency declared
by a published sibling package.

| Edge | Source |
|------|--------|
| E1 Layout -> Core | `source/timewarp-terminal-layout/timewarp-terminal-layout.csproj:23` |
| E2 Core grants internals to Layout | `source/timewarp-terminal/timewarp-terminal.csproj:27` |
| E3 Core -> Builder | `source/timewarp-terminal/timewarp-terminal.csproj:22` |
| E4 Core -> Flexbox | `source/timewarp-terminal/timewarp-terminal.csproj:23` |
| E5 Layout -> Flexbox | `source/timewarp-terminal-layout/timewarp-terminal-layout.csproj:22` |
| E6 Layout uses `IBuilder<T>` | `source/timewarp-terminal-layout/layout-builder.cs:12`, `global-usings.cs:10`; the csproj has no Builder reference |
| E7 Tests -> Core | `tests/Directory.Build.props:41` (all 54); also the `#:project` line of 43 runfiles, line 2 or 4 |
| E8 Tests -> Layout | line 2 of `tests/layout-01` to `layout-10` and `tests/table-widget-11-word-wrap.cs` |
| E9 Tests -> Jaribu | `tests/Directory.Build.props:28` |
| E10 Tests -> Amuru, Amuru.Tools | `tests/continuous-integration-build-01-gate.cs:2-3` (that file only) |
| E11 Samples -> Core | line 2 of five samples |
| E12 Samples -> Layout | `samples/layout-dashboard.cs:2` |
| E13 Dev CLI -> Core | `tools/dev-cli/Directory.Build.props:71` |
| E14 Dev CLI -> Amuru, Amuru.Tools, Nuru, Nuru.DevCli | `tools/dev-cli/Directory.Build.props:76-79` |
| E15 Amuru, Nuru, Jaribu -> `TimeWarp.Terminal` 2.0.0-beta.10 | nuspec files in the local NuGet cache at the versions pinned in `Directory.Packages.props:14-22` |

Left off the diagram: `TimeWarp.Build.Tasks` and `TimeWarp.SourceGenerators`
(`Directory.Build.props:77-78`) are org packages that every project references as build-only
(`PrivateAssets="all"`). Shouldly and the Roslyn analyzer packages are third party and appear in no
shipped signature. The nuspecs of Builder and Flexbox at the pinned versions list no dependencies.
The TimeWarp dependencies of `TimeWarp.Nuru.DevCli` were not established (**unverified**).

### Cycles

- **Shipped packages: none.** E1 is the only edge between the two packages. Builder and Flexbox
  depend on nothing.
- E2 is not a reference, but it ties the pair: Core knows its companion by name, and Layout calls
  the internal `Table.MeasureNaturalWidth()` (`widget-measure.cs:203`).
- **Development loop, not a package cycle.** E13, E14, E9, and E15 mean the repository is built and
  tested by tools that depend on an earlier `TimeWarp.Terminal`. The project reference replaces the
  package, as the comment at `Directory.Packages.props:8-13` describes for Amuru. A binary-breaking
  change to Core could therefore break this repository's own test framework and dev CLI. That
  consequence is a hypothesis; the `delivery` reviewer owns it.

### Transitive leaks

| Public signature | Type's package | Reaches a consumer through | Leak |
|------------------|----------------|----------------------------|------|
| `RuleBuilder`, `PanelBuilder`, `TableBuilder` (`rule-widget.cs:112`, `panel-widget.cs:259`, `table-builder.cs:29`) | Builder | E3, direct | no |
| `LayoutBuilder.Direction`, `Wrap`, `AlignItems`, `JustifyContent` (`layout-builder.cs:26,49,60,71`) | Flexbox | E5, direct | no |
| `LayoutBuilder : IBuilder<Layout>` (`layout-builder.cs:12`) | Builder | E1 then E3, transitive only | candidate, for the `layout` reviewer |

A consumer of Layout compiles today because Core brings Builder in. Layout does not declare the
dependency itself, so its public API relies on Core keeping E3. No Flexbox type appears in a public
Core signature; Core uses Flexbox in private Table methods (`widgets/table-widget.widths.cs`).

## Intended

```mermaid
graph TD
  Layout["TimeWarp.Terminal.Layout"] --> Core["TimeWarp.Terminal"]
  Core -. "forbidden: I1" .-x Layout
```

| # | Rule | Intent source | Machine check |
|---|------|---------------|---------------|
| I1 | `TimeWarp.Terminal` must not reference `TimeWarp.Terminal.Layout` | Design, `widgets/table-widget.widths.cs:22` | proposed: a `PackageConformance.Check` test over E1 to E6. While E1 exists, a reverse project reference would be circular |
| I2 | Table widths come from one Flexbox row in Core | Design, `widgets/table-widget.widths.cs:10-22`; task 049 | none for the edge; behavior in the `tests/table-widget-*` runfiles |
| I3 | Table natural width is measured in one place and shared with Layout through internals | Design, `widget-measure.cs:13-15`; task 054 | none |
| I4 | Both packages stay AOT and trim compatible | `IsAotCompatible` and its analyzers in both csproj files | existing: analyzer warnings are errors (`Directory.Build.props:47`) |
| I5 | Only Release builds pack, and sample or test steps must not change the packed bytes | Design, `tools/dev-cli/endpoints/workflow.cs:14-18`; `source/Directory.Build.props:9-15` | existing: the hash gate in `workflow.cs` |
| I6 | A release promotes the CI artifact and never rebuilds | Design, `workflow.cs:6-9` | existing in the release pipeline; no test |
| I7 | Deterministic-build property is set only for Release in CI | Design, `workflow.cs:19-21` | existing: `tests/continuous-integration-build-01-gate.cs` |
| I8 | This library may call `System.Console` | `.editorconfig` `[ganda.audit]`, which turns the banned-symbols checks off with that reason | not applicable |

No `ganda repo audit` check covers dependency direction (`--list-checks`, run 2026-12-23).

### Observed against intended

- **Forbidden edges: none.** I1 holds.
- **Cycles: none** between shipped packages.
- **Transitive leaks:** one candidate, E6.
- I4 to I7 are recorded as designed. Whether the code meets them is boundary work.

### Superseded history

Task 023 said the companion package keeps Core "at exactly one stable package" and that Core has no
Flexbox dependency. Task 049 later added E4 on purpose. The later decision stands, so E4 is not a
forbidden edge.

### Evidence gaps

| Question | Sources checked | Where the rule would live |
|----------|-----------------|---------------------------|
| Which dependencies may Core take, now that Flexbox is one of them? | Design regions, both csproj files, `ganda why` on `timewarp-terminal.csproj:22,23,27` | a Design region or a package conformance test |
| Why is Builder a dependency of Core? | `ganda why` finds only the migration commit `04c8f42e86`, with no task | same |
| With Flexbox now in Core, what still keeps Layout a separate package? | the reason given in task 023 was overtaken by task 049; no Design region covers it | a Design region on the Layout project |
| Which types may call `System.Console`? Three files do today | Purpose regions name `timewarp-console.cs` and `timewarp-terminal.cs` as wrappers; nothing forbids others | a banned-symbols rule with those files exempt |
| May production types depend on test doubles, as `Terminal.Instance` does on `TestTerminalContext`? | Design of `terminal-static.cs` and `test-terminal-context.cs` describes the lookup order, not a boundary | a Design region |

### Documentation compared last

- `readme.md:14`, `skills/terminal/SKILL.md:113`, and the Layout readme say Layout is not a
  dependency of Core. That matches E1 and I1.
- The remaining documentation belongs to the `docs-samples` boundary.

Status: complete
