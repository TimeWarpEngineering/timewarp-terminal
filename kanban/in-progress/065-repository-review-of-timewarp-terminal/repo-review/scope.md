# Repository review scope

- Trigger: ganda repo review (comprehensive), 2026-12-23
- Repository: TimeWarpEngineering/timewarp-terminal
- Source checkout: /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-terminal/master (branch master)
- Host task: 065 (kanban/to-do/065-repository-review-of-timewarp-terminal)

## Snapshot identity

- Reviewed revision: eb0ee81da38bf697c190cee3a7fa1510eba6eae7
- Local change identity: e69de29bb2d1d6434b8b29ae775ad8c2e48c5391
- Excluded host folder: kanban/to-do/065-repository-review-of-timewarp-terminal
- Host checkout (not the reviewed snapshot): /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-terminal/task-065-repository-review-of-timewarp-terminal at 5af21a3601e426a9bbbf157545b36d3f5f9b29b5

Identity and changed paths are the Flow 253 identity and per-path commands, run in the source
checkout with `<sha>` = the reviewed revision and `<host>` = the excluded host folder.

## Changed paths

- none

## Boundaries

One unit of the boundary-review phase each, in risk order. Together they hold all 163 tracked files
outside `kanban/`, each file in exactly one boundary. Paths are relative to the source checkout.

| Order | Slug | Paths | Files | Lines | Why this order |
|-------|------|-------|-------|-------|----------------|
| 1 | `core-io` | `source/timewarp-terminal/`: `iconsole.cs`, `iterminal.cs`, `timewarp-console.cs`, `timewarp-terminal*.cs`, `terminal-static.cs`, `terminal-static.console.cs`, `terminal-static.write.cs`, `test-console.cs`, `test-terminal*.cs`, `type-stem-identifier-attribute.cs`, `global-usings.cs`, `timewarp-terminal.csproj`, `AGENTS.md`. Tests: `cancel-key-press-*`, `console-encoding-*`, `plain-main-*`, `rich-input-*`, `stream-access-*`, `test-terminal-context-*`, and `terminal-*` except `terminal-static-05-widgets.cs` | 35 | 8923 | public contracts, ambient and global state, most consumers |
| 2 | `widgets` | `source/timewarp-terminal/widgets/` except `ansi-string-utils*.cs` and `unicode-width.cs`; `source/timewarp-terminal/terminal-static.widgets.cs`. Tests: `table-widget-*`, `panel-widget-*`, `rule-widget-*`, `terminal-static-05-widgets.cs` | 36 | 8546 | the most involved logic: width solving and cell layout |
| 3 | `ansi-text` | `source/timewarp-terminal/`: `ansi-*.cs`, `terminal-hyperlink-extensions.cs`, `widgets/ansi-string-utils*.cs`, `widgets/unicode-width.cs`. Tests: `ansi-string-utils-*`, `hyperlink-*`, `unicode-width-*` | 13 | 3530 | every widget depends on it; escape-sequence safety |
| 4 | `layout` | `source/timewarp-terminal-layout/`. Tests: `layout-*` | 23 | 2032 | second package; no consumer found outside this repository |
| 5 | `delivery` | `tools/dev-cli/`, `.github/`, `.githooks/`, `.config/`, `.tools/`, `.vscode/`, `msbuild/`, `Directory.*.props`, `source/Directory.Build.props`, `tests/Directory.Build.props`, `tests/coverage.runsettings`, `tests/continuous-integration-build-01-gate.cs`, `timewarp-terminal.slnx`, `global.json`, `.editorconfig`, `.envrc`, `.gitignore` | 33 | 3277 | release pipeline; not shipped |
| 6 | `docs-samples` | `samples/`, `documentation/`, `skills/`, `readme.md`, `glossary.md`, `license`, `assets/`, `.agent/`, `.memsearch/` | 23 | 3338 | derived output; checked for drift last |

Neighbours a reviewer may read for their public surface: `core-io` and `ansi-text` for every source
boundary, `widgets` for `layout`, and the source of whatever a document describes for `docs-samples`.
Leads for each boundary are at the end of `inventory.md`.

Out of scope: `kanban/` (task history, read only as `ganda why` evidence), `bin/` (ignored build
output), and other repositories except as consumer evidence.

## Budgets

The limits are in `state.md`. The six boundaries fit the limit of 6 boundary reviews, and the largest
has 36 files against the limit of 40 per reviewer. From here the plan is 11 units when no drift or
route adds more: 6 boundary reviews, synthesis, up to 2 challenge rounds, disposition, and
recommendations. The limit is 24 units per run.

Reviewers: the inventory was written by claude-opus-5-6. A challenge needs a reviewer other than the
one that raised the finding, on a different model where one is available.

Status: complete
