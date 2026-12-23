# Inventory

Read from the source checkout
`/home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-terminal/master`. Paths below are
relative to it. Method: every manifest and every `Purpose`/`Design` region was read, declarations
and references were listed by search. Most method bodies were not read; that is the boundary phase.

## Snapshot

- Reviewed revision: `eb0ee81da` on `master` (identity in `scope.md`).
- `git status --porcelain` is empty. No uncommitted files. The only ignored path present is `bin/`
  (a built `dev` binary).
- `HEAD` of the source checkout is `5af21a3`. `git diff --stat eb0ee81da HEAD` lists one file, the
  host task's own `task.md`, which is excluded from the identity. The code under review is unchanged.
- 163 tracked files outside `kanban/`. `kanban/` holds task history and is not a review boundary.

## Projects and packages

| Project | Kind | Files | Role |
|---------|------|-------|------|
| `source/timewarp-terminal/timewarp-terminal.csproj` | packable, `TimeWarp.Terminal` | 39 `.cs` | console abstraction, test doubles, ANSI text, widgets |
| `source/timewarp-terminal-layout/timewarp-terminal-layout.csproj` | packable, `TimeWarp.Terminal.Layout` | 11 `.cs` | flexbox composition of the widgets |
| `tools/dev-cli/dev.cs` | runfile, not packed, AOT publish | 8 `.cs` | build, test, sample check, CI and release pipeline |
| `tests/*.cs` | 54 Jaribu runfiles | 54 | see **Tests** |
| `samples/*.cs` | 6 runfiles | 6 | run with `--help` by CI |

- `timewarp-terminal.slnx` lists the two source projects only.
- Both packages target `net11.0` (`Directory.Build.props:19`) and share version `2.0.0-beta.11`
  (`source/Directory.Build.props:28`).
- Versions are central (`Directory.Packages.props`). SDK is `11.0.100`, `latestFeature`
  (`global.json`). One local tool, `dotnet-coverage` (`.config/dotnet-tools.json`).
- Both packages set `IsAotCompatible`, `EnableTrimAnalyzer`, and `EnableAotAnalyzer`
  (`timewarp-terminal.csproj:16-18`, `timewarp-terminal-layout.csproj:16-18`).
- Packing runs only in Release (`source/Directory.Build.props:14`).
- No non-.NET manifests.

## Ownership

From types, namespaces, and Purpose and Design regions. All shipped types are in one namespace,
`TimeWarp.Terminal`, in both packages.

| Responsibility | Owner |
|----------------|-------|
| Line I/O contract | `iconsole.cs` (`IConsole`) |
| Interactive contract: cursor, keys, capabilities | `iterminal.cs` (`ITerminal : IConsole`, re-declares sync writes with `new`) |
| Production `IConsole` | `timewarp-console.cs` |
| Production `ITerminal` | `timewarp-terminal.cs`, `timewarp-terminal.geometry.cs` |
| Static facade over the current terminal | `terminal-static.cs` and its `.console`, `.write`, `.widgets` parts |
| Ambient async-local test terminal | `test-terminal-context.cs`; `Terminal.Instance` reads it first (`terminal-static.cs`) |
| Test doubles | `test-console.cs`; `test-terminal.cs`, `test-terminal.input.cs` |
| Analyzer opt-out attribute, matched by simple name | `type-stem-identifier-attribute.cs` |
| SGR constants, color mapping, `string` color extensions | `ansi-colors.cs`, `ansi-color-extensions.cs` |
| OSC 8 links and URL sanitizing | `ansi-hyperlink-extensions.cs`, `terminal-hyperlink-extensions.cs` |
| ANSI-aware strip, measure, pad, truncate, wrap | `widgets/ansi-string-utils.cs`, `widgets/ansi-string-utils.wrap.cs` |
| Cell width of runes and graphemes | `widgets/unicode-width.cs` |
| Table: model, builder, row rendering, width solving | `widgets/table-*.cs`, `widgets/column-drop.cs`, `widgets/truncate-mode.cs` |
| Panel, Rule, and their builders | `widgets/panel-widget.cs`, `widgets/rule-widget.cs` |
| Box and line glyphs | `widgets/box-chars.cs`, `widgets/line-style.cs`, `widgets/border-style.cs` |
| `ITerminal.Write*` for widgets | `widgets/terminal-{panel,rule,table}-extensions.cs` |
| Layout model and builders | `layout.cs`, `layout-builder.cs`, `flex-item-builder.cs`, `layout-item.cs`, `layout-box.cs` |
| Layout solving, canvas composition, leaf measurement | `layout-engine.cs`, `layout-canvas.cs`, `widget-measure.cs` |
| `WriteLayout` | `terminal-layout-extensions.cs`, `terminal-layout-facade.cs` |
| Build, test, sample check | `tools/dev-cli/endpoints/{build,test,verify-samples}.cs` |
| CI and release pipeline | `tools/dev-cli/endpoints/workflow*.cs`, `.github/workflows/workflow.yml` |

Direct `System.Console` calls in `source/` are confined to `timewarp-console.cs`,
`timewarp-terminal.cs`, and `timewarp-terminal.geometry.cs`.

## Public API surface

- `TimeWarp.Terminal`: 33 public types. Largest by public members: `AnsiColors` (constants),
  `TestTerminal`, `AnsiColorExtensions`, the `Terminal` facade, `TimeWarpTerminal`, `TestConsole`.
  - Contracts: `IConsole`, `ITerminal`.
  - Implementations: `TimeWarpConsole`, `TimeWarpTerminal`, `TestConsole`, `TestTerminal`.
  - Statics: `Terminal`, `TestTerminalContext`, `AnsiColors`, `AnsiHyperlinks`, `AnsiStringUtils`,
    `UnicodeWidth`, `BoxChars`, `LineChars`.
  - Extensions: `AnsiColorExtensions`, `AnsiHyperlinkExtensions`, `TerminalHyperlinkExtensions`,
    `TerminalPanelExtensions`, `TerminalRuleExtensions`, `TerminalTableExtensions`.
  - Widgets: `Table`, `TableBuilder`, `TableColumn`, `Panel`, `PanelBuilder`, `Rule`, `RuleBuilder`.
  - Enums: `Alignment`, `BorderStyle`, `LineStyle`, `TruncateMode`, `ColumnDrop`.
  - Attribute: `TypeStemIdentifierAttribute`.
- `TimeWarp.Terminal.Layout`: 6 public types: `Layout`, `LayoutBuilder`, `FlexItemBuilder`,
  `LayoutBox`, `TerminalLayoutExtensions`, `TerminalLayout`.
- Dev CLI routes declared here: `build`, `test` (`--coverage`), `verify-samples`, `workflow`. More
  routes come from the `TimeWarp.Nuru.DevCli` package content files.
- No HTTP endpoints and no consumer templates.

### Consumers

`TimeWarp.Terminal` is pinned in `Directory.Packages.props` by 24 other repositories checked out on
this machine, among them timewarp-nuru, timewarp-amuru, timewarp-jaribu, timewarp-ganda,
timewarp-flow, timewarp-builder, and timewarp-flexbox. Pins run from `2.0.0-beta.1` to
`2.0.0-beta.10`. The same search of `*.csproj`, `*.props`, and `*.cs` in `master` checkouts found no
reference to `TimeWarp.Terminal.Layout` outside this repository. Repositories not checked out here
were not searched.

## Generators, analyzers, and emitted code

- This repository ships no generator, analyzer, or template.
- Generated into the core package: one `[GeneratedRegex]` (`widgets/ansi-string-utils.cs:49`).
- Used at build time: `TimeWarp.SourceGenerators` (TWA and TW rules), `TimeWarp.Build.Tasks`, three
  Roslynator packages, NetAnalyzers, and CodeStyle (`Directory.Build.props:72-78`). Warnings are
  errors (`:47`).
- `TimeWarp.Nuru` emits the dev CLI's dispatch. Emitted files go to `artifacts/generated/`, which is
  absent from this checkout, so emitted code is **unverified** here.

## Tests

54 runfiles: 43 reference the core project and 11 the layout project. `dev test` runs every
`tests/*.cs`, one process each, and fails if any fails (`tools/dev-cli/endpoints/test.cs`).

| Area | Test files | Count |
|------|-----------|-------|
| Contracts, facade, terminals, test doubles | `cancel-key-press-*`, `console-encoding-*`, `plain-main-*`, `rich-input-*`, `stream-access-*`, `terminal-*` except `-05-widgets`, `test-terminal-context-*` | 19 |
| ANSI text and width | `ansi-string-utils-*`, `hyperlink-*`, `unicode-width-*` | 6 |
| Widgets | `table-widget-*`, `panel-widget-*`, `rule-widget-*`, `terminal-static-05-widgets` | 18 |
| Layout | `layout-*` | 10 |
| Build properties | `continuous-integration-build-01-gate` | 1 |

- No test runs a `tools/dev-cli` handler. One case in `continuous-integration-build-01-gate.cs:54-56`
  reads the text of `workflow.cs`. The release pipeline has no behavior test in this repository.
- `cancel-key-press-01-basic.cs` is the one file without Jaribu test methods; it is top-level code.
- Coverage includes only `TimeWarp.Terminal` and `TimeWarp.Terminal.Layout`
  (`tests/coverage.runsettings`). No coverage result is recorded in the checkout.

## Leads for the boundary reviewers

Observations from this pass. They are **not findings**: none was traced to a trigger and impact, and
none has an ID. A reviewer confirms or drops each one.

| Boundary | Lead |
|----------|------|
| `core-io` | `Terminal.Instance` (production) reads `TestTerminalContext.Current` (test double), and the context calls back into `Terminal` for the format provider: a two-way type dependency inside the package. |
| `core-io` | `IConsole` and `ITerminal` declare the same sync writes twice, and four classes implement them. `source/timewarp-terminal/AGENTS.md` lists the files that must change together. |
| `core-io` | `Terminal.Instance` has a process-global setter whose side effect rebinds the Ctrl+C forwarder; an async-local `Use` scope does not move it. |
| `core-io` | `tests/cancel-key-press-01-basic.cs` prints `FAILED` and then runs a bare `return;`, and the file sets no exit code. `dev test` judges a runfile by exit code only (`tools/dev-cli/endpoints/test.cs`), so a failed check here may pass CI. |
| `ansi-text` | `ansi-colors.cs` carries a "RELEASE NOTE (1.0)" in its Design region. |
| `widgets`, `layout` | `ToCell` exists twice with the same rule and near-identical text: `widgets/table-widget.widths.cells.cs:153` and `layout-engine.cs:320`. Both also hold a two-pass Flexbox solve. |
| `widgets` | Table fits redirected output by natural width; panels, rules, and layouts render at `WindowWidth` (`terminal-static.widgets.cs` Design). |
| `layout` | `InternalsVisibleTo` serves one call, `Table.MeasureNaturalWidth()` (`widget-measure.cs:203`). The two packages ship separately. |
| `layout` | `LayoutLeaf` is a kind enum plus four nullable payloads; `LayoutChild` holds a nullable leaf and a nullable nested container (`layout-item.cs:40-58`). |
| `layout` | `[TypeStemIdentifier("Public contract name; ...")]` sits on members of `internal` types (`layout-item.cs`, `widget-measure.cs`, `layout-engine.cs`). |
| all source | All 50 `.cs` files under `source/` open with a file-wide `#region Design` holding one boilerplate line and the code itself, with the real regions nested inside. |
| `delivery` | Sample verification is written twice: `verify-samples.cs` and `workflow.cs:276`. They differ on failure (`Environment.Exit(1)` against an exception). |
| `delivery` | `test.cs` Design says 47 runfiles; there are 54. |
| `delivery` | Tests and dev CLI run on Jaribu, Amuru, and Nuru, which are built against an earlier `TimeWarp.Terminal` and get this repository's build instead (see `architecture.md`). |
| `docs-samples` | `documentation/dependents.md` lists 6 dependents; 24 repositories here pin the package. `glossary.md` holds only the example rows. |

Status: complete
