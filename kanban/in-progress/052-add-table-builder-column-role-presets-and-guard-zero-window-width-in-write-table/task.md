# Add TableBuilder column role presets and guard zero WindowWidth in WriteTable

## Description

`TimeWarp.Terminal` 2.0.0-beta.5 introduced `TableColumn.Shrink` and `TableColumn.DropPriority` (task 049), and task 051 moved redirected natural-width rendering into `ITerminal.WriteTable`. To use those options cleanly across CLI commands, `timewarp-ganda` task 785 built three local helpers under `source/timewarp-ganda-foundation/terminal/`:

- `TableColumnPresets` (`AddKeyColumn`, `AddTextColumn`, `AddContentColumn`, `AddOptionalColumn`)
- `ColumnDrop` (named drop ranks so call sites do not pass raw integers)
- `TableFit` (which wrapped redirected natural width plus a `WindowWidth < 1` guard)

These belong in `TimeWarp.Terminal` itself so every CLI using `TableBuilder` and `WriteTable` gets the same column roles and headless safety without re-implementing local helpers.

## Requirements

### 1. Column role presets on `TableBuilder`

Add public `ColumnDrop` enum and four fluent methods on `TableBuilder` (in namespace `TimeWarp.Terminal`):

- **`ColumnDrop` enum** (higher value is removed first; equal values remove the rightmost column):
  - `First = 400` — removed before the other ranks
  - `Next = 300` — removed after `First`
  - `Later = 200` — removed after `Next`
  - `Last = 100` — removed after `Later` (last optional rank to drop)
  *(Note: `timewarp-ganda` task 785 had `Last = 200` and `Later = 100`, which read backwards; fix the order here before making the enum public.)*
- **`AddKeyColumn(string header, Alignment alignment = Alignment.Left, int? minWidth = null, int? maxWidth = null, TruncateMode truncateMode = TruncateMode.End)`**
  - Sets `Shrink = false` (`Grow` remains `false`, `DropPriority` remains `null`). For identifier/key columns that must stay whole (e.g., `Repo`, `Id`, `#`, `Package`, `Version`).
- **`AddTextColumn(string header, Alignment alignment = Alignment.Left, int? minWidth = null, int? maxWidth = null, TruncateMode truncateMode = TruncateMode.End)`**
  - Sets `Grow = true` (`Shrink` remains `true`, `DropPriority` remains `null`). For the primary free-text column (e.g., `Title`, `Task`, `Message`) that grows into spare width and truncates with `…` when narrow.
- **`AddContentColumn(string header, Alignment alignment = Alignment.Left, int? minWidth = null, int? maxWidth = null, TruncateMode truncateMode = TruncateMode.End)`**
  - Sets `Grow = false` and `Shrink = true` (`DropPriority` remains `null`). For a free-text column that keeps its content width without claiming spare width and truncates only when the terminal is narrower than that content (useful for a second free-text column so `Grow` does not split spare width evenly and clip the longer cell).
- **`AddOptionalColumn(string header, ColumnDrop drop, Alignment alignment = Alignment.Left, int? minWidth = null, int? maxWidth = null, TruncateMode truncateMode = TruncateMode.End)`**
  - Sets `DropPriority = (int)drop`. Removed whole at its named rank before any remaining column shrinks.
- Validate `header` (`ArgumentException.ThrowIfNullOrEmpty(header)`) consistent with the rest of `TableBuilder` / `TableColumn` and add XML docs on every new public member.

### 2. Guard `WindowWidth < 1` in `WriteTable`

- In `source/timewarp-terminal/widgets/terminal-table-extensions.cs`, `RenderForOutput(ITerminal terminal, Table table)` currently calls `table.Render(terminal.WindowWidth)` whenever `!terminal.IsOutputRedirected`.
- In headless or no-`TERM` environments, `Console.WindowWidth` can return `0` without throwing `IOException`, causing `Table.Render(0)` to return zero lines and hide the entire table (observed in `timewarp-ganda` task 779).
- When `!terminal.IsOutputRedirected` and `terminal.WindowWidth < 1`, fall back to `table.Render()` (the default 80-column render) instead of `table.Render(0)`.
- `Table.Render(int)` with an explicit width keeps its existing behavior.

### 3. Tests and documentation

- Add a Jaribu test runfile (with executable bit set) covering:
  - Each of the four `TableBuilder` presets and every forwarded option (`Alignment`, `MinWidth`, `MaxWidth`, `TruncateMode`)
  - `ColumnDrop` removal order (`First` → `Next` → `Later` → `Last`) while key columns stay whole
  - `AddTextColumn` + `AddContentColumn` staying whole when the table fits and when redirected
  - `WriteTable` with `IsOutputRedirected = false` and `WindowWidth = 0` (and negative width) falling back to default width and printing the table instead of empty output
- Document the column role presets, `ColumnDrop`, and the `WindowWidth < 1` fallback in `readme.md` and XML docs.

## Goal (implementer restatement)

Move the column-role helpers that `timewarp-ganda` built locally into `TimeWarp.Terminal`, and stop `WriteTable` from printing nothing when a headless terminal reports `WindowWidth` 0.

Acceptance, in my words:

- A public `ColumnDrop` enum exists with `First = 400`, `Next = 300`, `Later = 200`, `Last = 100` (higher drops first).
- `TableBuilder` has `AddKeyColumn` (`Shrink = false`), `AddTextColumn` (`Grow = true`), `AddContentColumn` (`Grow = false`, `Shrink = true`), and `AddOptionalColumn` (`DropPriority = (int)drop`). Each forwards alignment, min width, max width, and truncate mode, rejects a null or empty header, and has XML docs.
- A narrow render keeps key columns whole, drops optional columns First, then Next, then Later, then Last, and truncates the text column with `…`.
- `WriteTable` on a non-redirected terminal with `WindowWidth < 1` renders at the default 80 columns instead of `Render(0)`. `Table.Render(int)` is unchanged.
- A new executable Jaribu runfile covers the presets, forwarded options, drop order, text plus content columns staying whole (fitted and redirected), and the zero and negative width fallback.
- `readme.md` documents the presets, `ColumnDrop`, and the fallback.
- `./bin/dev build` and the new test file pass. CI runs the full suite; the host runs the audit.

## Checklist

- [x] Add public `ColumnDrop` enum (`First = 400`, `Next = 300`, `Later = 200`, `Last = 100`)
- [x] Add `AddKeyColumn`, `AddTextColumn`, `AddContentColumn`, and `AddOptionalColumn` to `TableBuilder`
- [x] Guard `terminal.WindowWidth < 1` in `TerminalTableExtensions.RenderForOutput` (fall back to `table.Render()`)
- [x] Add executable Jaribu test runfile covering presets, drop order, and `WindowWidth <= 0` fallback
- [x] Update `readme.md` and XML docs
- [x] `./bin/dev build` and every Jaribu runfile under `tests/` pass
- [ ] `ganda repo audit` — host audit step after the push

## Acceptance criteria

- `TableBuilder` exposes `AddKeyColumn`, `AddTextColumn`, `AddContentColumn`, and `AddOptionalColumn`, with `ColumnDrop` ordered `First` (400) → `Next` (300) → `Later` (200) → `Last` (100).
- Rendering a narrow table with key + text + optional columns keeps key columns whole, drops optional columns in `First` → `Next` → `Later` → `Last` order, and truncates text with `…`.
- `terminal.WriteTable(table)` with `IsOutputRedirected = false` and `WindowWidth = 0` renders the table (does not return empty output) and prints key columns whole.
- `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` pass.

## Session

- Created: 115728 (2026-12-05)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 07ab68e7-9900-4785-925e-9548b88d7046, max-turns 500, Done — 2026-12-05T06:59:13Z
- Review oracle: tw-implementation-review round 1 by Grok (grok-4.7), effort 2, roster general, turn cap 120, session 7337c736-6be6-4bde-9636-75dcb77233f9, ganda session 177247; disposition clean (0 open) — 2026-12-05
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session 7337c736-6be6-4bde-9636-75dcb77233f9, max-turns 120, artifacts general.md, merged.md, disposition.md — 2026-12-05T07:05:20Z
- CI fix: run 47492455870 on `81388d2` failed TWA0023 after the SourceGenerators beta.21 bump. The local build also failed TWA0053 and TW0007. Fixed on this branch.
- CI fix: run 47496167606 attempt 2 on `611ea52` failed TWA0053 and TWA0023 while compiling `tools/dev-cli`. The pinned DevCli package also renamed the check-version and packages-artifact members the release pipeline calls. Fixed on this branch.

- CI fix (third layer, samples): run 47497481829 on `2a22eb9` passed Clean and Build, then failed Verify Samples at `samples/emoji-table-widget.cs` with TWA0053 (seven comments outside a Purpose/Design region) and TWA0023 (`terminal` must end with the type stem `TimeWarpTerminal`). See `## Resume: fix the samples`.
- Samples fix: all six samples now pass `./bin/dev verify-samples` (implementer-claude, claude-opus-5-5) — 2026-12-05
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 10aea697-f553-47a8-8594-35942b39a07c, max-turns 500, Done — 2026-12-05T11:00:50Z
- Review oracle: tw-implementation-review round 2 by Grok (grok-4.7), effort 3, roster general, turn cap 200, session f3d4b3a6-1843-4828-a771-20b0423a35de, ganda session 907080 — 2026-12-05. M1 open (suggestion). Disposition not closed.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session f3d4b3a6-1843-4828-a771-20b0423a35de, max-turns 200, artifacts general.md, merged.md, disposition.md — 2026-12-05T11:08:30Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 9fad089e-efef-4911-96e6-881d12dfcce4, max-turns 500, Done — 2026-12-05T11:09:14Z
- Review oracle: tw-implementation-review round 3 by Grok (grok-4.7), effort 2, roster general, turn cap 120, session f7adf851-5764-4f35-b8e7-110c28a05466, ganda session 907080 — 2026-12-05. M1 fixed (suggestion). Disposition clean.

## Resume: fix the samples

The feature in this task is finished and reviewed. Do not re-implement or re-review it. What is left is one more layer of the analyzer migration.

Context: `ganda repo audit --fix` bumped `TimeWarp.SourceGenerators` to 1.0.0-beta.21 on this branch. That turned TWA0023, TWA0053, and TW0007 into errors across the whole repo, in files this task never touched. `source/`, `tests/`, and `tools/dev-cli/` are already fixed on this branch. `samples/` is the only part left.

Do this:

- Fix all six samples in one pass, not only the one CI named. CI stops at the first failing sample: `emoji-table-widget.cs`, `hyperlink-widget.cs`, `layout-dashboard.cs`, `panel-widget.cs`, `rule-widget.cs`, `table-widget.cs`.
- Follow the same conventions the earlier fixes on this branch used: locals end with the type stem, why and constraints go in a Design region, comments that restate the code are deleted.
- Samples are what a reader copies. Keep them readable, and keep their output the same.
- Validate with the sample step only: `./bin/dev verify-samples` must pass for every sample. Do not run the full test suite; the tests were already run under the new analyzers and nothing in `samples/` feeds them.
- Add the result to `## Results`.

why: Steven 2026-12-05, "relaunch it and fix the samples", and tell the agent what is going on so it does not have to find out.

## Review

- Round 1: Done (clean, no findings)
- Round 2: Blocked — open M1
- Round 3: Done
## Notes

- No version bump in this task. Release `2.0.0-beta.6` is a separate task after this merges.
- Follow-up consumer task: `timewarp-ganda` task 795 adopts these APIs, removes `source/timewarp-ganda-foundation/terminal/`, and applies `AddKeyColumn` / `AddTextColumn` to `ganda reposet show`.
- why: Steven 2026-12-05, asked whether the table column presets and `TableFit` helpers belong in `timewarp-terminal` itself and chose "Move first."

## Results

Adds column role presets to `TableBuilder` so CLIs stop re-implementing them: `AddKeyColumn` (`Shrink = false`), `AddTextColumn` (`Grow = true`), `AddContentColumn` (`Grow = false`, `Shrink = true`), and `AddOptionalColumn` (`DropPriority` from a new public `ColumnDrop` enum: `First = 400`, `Next = 300`, `Later = 200`, `Last = 100`). Each preset forwards alignment, min width, max width, and truncate mode, and rejects a null or empty header. `ColumnDrop` also has `None = 0` because CA1008 requires a zero member on a public enum; it is `default(ColumnDrop)`, not a rank, and `AddOptionalColumn` leaves `DropPriority` null for it. `WriteTable` on a non-redirected terminal whose `WindowWidth` is below 1 (a headless session with no `TERM` can report 0) now renders at the default 80 columns via `Table.Render()` instead of `Render(0)`, which printed nothing. `Table.Render(int)` is unchanged. The readme and XML docs describe the presets, `ColumnDrop`, and the fallback. No version bump; `2.0.0-beta.6` is a separate task.

Files: `source/timewarp-terminal/widgets/column-drop.cs` (new), `source/timewarp-terminal/widgets/table-builder.cs`, `source/timewarp-terminal/widgets/terminal-table-extensions.cs`, `tests/table-widget-10-column-roles.cs` (new, executable), `readme.md`, `documentation/styling.md` (new).

Audit fix pass: `readme.md` reached 521 lines and failed `source-file-line-cap` (cap 500). The ANSI colors, `ConsoleColor`, hyperlinks, and `AnsiStringUtils` sections moved to `documentation/styling.md`; the readme keeps a short section that links there (absolute GitHub URL, since the readme is packed into the nupkg). The readme is now 412 lines.

CI on `81388d2` (run 47492455870) failed after `TimeWarp.SourceGenerators` 1.0.0-beta.21 turned TWA0023, TWA0053, and TW0007 into errors. Locals and private parameters now end with the type stem. Public contract names and the `System.Console` mirrors (`In`, `Out`, `Error`, `ForegroundColor`, `BackgroundColor`, and the `SetIn` / `SetOut` / `SetError` parameters) keep their names under `[TypeStemIdentifier]` with a reason, so named arguments stay. Member XML documentation stays attached to each member inside a file-level Design region, because the package generates documentation. File-level `using` directives moved to `global-usings.cs`. A bright-blue SGR note in `tests/terminal-static-06-color.cs` no longer puts `104` in parentheses, which TWA0054 treats as dated text.

CI on `611ea52` (run 47496167606, attempt 2) compiled `tools/dev-cli/dev.cs` and failed the same analyzers there, plus calls to DevCli members that 4.0.0-beta.20 renamed. Dev-cli locals and record parameters now end with the type stem. Banner comments and XML summaries that restated the route descriptions are gone; the why for clearing packages, requiring both package files, sample working directories, and the non-fatal site rebuild sits in Design. The release pipeline reads `LastCheckVersionOutcome`, `GitHubPackageFeedUnreadableException`, `PackagesArtifactStatus`, and `RunArtifact`.

CI on `2a22eb9` (run 47497481829) passed Clean and Build, then failed Verify Samples under the same analyzers. All six samples are fixed in one pass: the `terminal` local is now `timeWarpTerminal` (TWA0023), and comments outside a region are gone (TWA0053). Section comments that restated the `WriteLine` headings were deleted. The GitHub issue links, the Unicode width notes in `emoji-table-widget.cs`, and the Grow semantics note for example 13 in `table-widget.cs` moved into a Design region. The diff touches only identifiers and comments, so every sample prints the same output.

### How to validate

The dev CLI `test` command takes no file argument, so each runfile ran alone with `dotnet run --file`, one after another. `./bin/dev test` with no argument was not run. `./bin/dev deps check` was not run; this fix did not change a package reference. `ganda repo audit` is the host audit step.

- `./bin/dev build` — succeeded, 0 warnings, 0 errors
- `dotnet run --file tests/ansi-string-utils-01-basic.cs` — passed, 21 tests
- `dotnet run --file tests/ansi-string-utils-02-wrap-text.cs` — passed, 15 tests
- `dotnet run --file tests/ansi-string-utils-03-emoji-width.cs` — passed, 7 tests
- `dotnet run --file tests/cancel-key-press-01-basic.cs` — passed (custom runner, all checks printed)
- `dotnet run --file tests/console-encoding-01-basic.cs` — passed, 22 tests
- `dotnet run --file tests/continuous-integration-build-01-gate.cs` — passed, 5 tests
- `dotnet run --file tests/hyperlink-01-basic.cs` — passed, 25 tests
- `dotnet run --file tests/layout-01-basic.cs` — passed, 1 test
- `dotnet run --file tests/layout-02-row-column.cs` — passed, 2 tests
- `dotnet run --file tests/layout-03-grow.cs` — passed, 1 test
- `dotnet run --file tests/layout-04-wrap.cs` — passed, 1 test
- `dotnet run --file tests/layout-05-nesting.cs` — passed, 1 test
- `dotnet run --file tests/layout-06-emoji-ansi.cs` — passed, 1 test
- `dotnet run --file tests/layout-07-rounding.cs` — passed, 3 tests
- `dotnet run --file tests/layout-08-min-width.cs` — passed, 1 test
- `dotnet run --file tests/layout-09-terminal-extensions.cs` — passed, 4 tests
- `dotnet run --file tests/layout-10-widgets.cs` — passed, 1 test
- `dotnet run --file tests/panel-widget-01-basic.cs` — passed, 19 tests
- `dotnet run --file tests/panel-widget-02-terminal-extensions.cs` — passed, 9 tests
- `dotnet run --file tests/panel-widget-03-word-wrap.cs` — passed, 10 tests
- `dotnet run --file tests/plain-main-01-capture.cs` — passed, 1 test
- `dotnet run --file tests/rich-input-01-basic.cs` — passed, 25 tests
- `dotnet run --file tests/rule-widget-01-basic.cs` — passed, 10 tests
- `dotnet run --file tests/rule-widget-02-terminal-extensions.cs` — passed, 9 tests
- `dotnet run --file tests/stream-access-01-basic.cs` — passed, 17 tests
- `dotnet run --file tests/stream-access-02-terminal.cs` — passed, 19 tests
- `dotnet run --file tests/table-widget-01-basic.cs` — passed, 10 tests
- `dotnet run --file tests/table-widget-02-borders.cs` — passed, 6 tests
- `dotnet run --file tests/table-widget-03-styling.cs` — passed, 11 tests
- `dotnet run --file tests/table-widget-04-expand.cs` — passed, 7 tests
- `dotnet run --file tests/table-widget-05-shrink.cs` — passed, 16 tests
- `dotnet run --file tests/table-widget-06-emoji.cs` — passed, 3 tests
- `dotnet run --file tests/table-widget-07-grow.cs` — passed, 12 tests
- `dotnet run --file tests/table-widget-08-shrink-drop.cs` — passed, 12 tests
- `dotnet run --file tests/table-widget-09-natural-width.cs` — passed, 6 tests
- `dotnet run --file tests/table-widget-10-column-roles.cs` — passed, 9 tests
- `dotnet run --file tests/terminal-color-state-01-basic.cs` — passed, 7 tests
- `dotnet run --file tests/terminal-control-utilities-01-basic.cs` — passed, 13 tests
- `dotnet run --file tests/terminal-cursor-properties.cs` — passed, 8 tests
- `dotnet run --file tests/terminal-static-01-basic.cs` — passed, 10 tests
- `dotnet run --file tests/terminal-static-02-properties.cs` — passed, 10 tests
- `dotnet run --file tests/terminal-static-03-operations.cs` — passed, 7 tests
- `dotnet run --file tests/terminal-static-04-format.cs` — passed, 18 tests
- `dotnet run --file tests/terminal-static-05-widgets.cs` — passed, 16 tests
- `dotnet run --file tests/terminal-static-06-color.cs` — passed, 14 tests (rerun after the TWA0054 comment fix)
- `dotnet run --file tests/terminal-static-08-color.cs` — passed, 13 tests
- `dotnet run --file tests/terminal-static-08-geometry.cs` — passed, 13 tests
- `dotnet run --file tests/terminal-static-08-streams.cs` — passed, 18 tests
- `dotnet run --file tests/terminal-window-buffer-geometry.cs` — passed, 9 tests
- `dotnet run --file tests/test-terminal-context-01-integration.cs` — passed, 12 tests
- `dotnet run --file tests/unicode-width-01-basic.cs` — passed, 21 tests

`table-widget-10-column-roles.cs` still covers the presets, drop order, and the `WindowWidth` below 1 fallback: 9 passed, including `Should_drop_optional_columns_first_next_later_last` and `Should_render_default_width_when_window_width_is_below_one`.

CI fix for run 47496167606. `./bin/dev test` takes no file argument, so the covering runfile ran with `dotnet run --file`. `./bin/dev deps check` was not run; this fix did not change a package reference.

- `dotnet build tools/dev-cli/dev.cs` — succeeded, 0 warnings, 0 errors
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` — installed `./bin/dev`
- `./bin/dev build` — succeeded, 0 warnings, 0 errors
- `dotnet run --file tests/continuous-integration-build-01-gate.cs` — passed, 5 tests

Samples fix for run 47497481829. Only the sample step ran, as the resume note asks; nothing in `samples/` feeds the tests.

- `./bin/dev verify-samples` — passed, all 6 samples verified (`emoji-table-widget.cs`, `hyperlink-widget.cs`, `layout-dashboard.cs`, `panel-widget.cs`, `rule-widget.cs`, `table-widget.cs`)

Review round 2 fix (M1): the two walk prompts committed at the repository root by the CI-fix passes, `oracle-ci-fix-1-20261205t070928139z.prompt.md` and `oracle-ci-fix-2-20261205t075329019z.prompt.md`, are deleted. They were not product code, docs, or audit output. No product code changed in this pass.

- `./bin/dev build` — succeeded, 0 errors
- No test file covers the deleted files, so no runfile was rerun.

### Review

- Rounds: 3. Roster: general. Effort: 2, then 3, then 2.
- Counts (round 3 ledger): bug 0 open / 0 fixed / 0 wontfix; suggestion 0 open / 1 fixed / 0 wontfix; nit 0 / 0 / 0.
- Disposition: clean. M1 (suggestion) is fixed: the two root oracle prompts are deleted and nothing replaces them. No wontfix and no escalation. Round 1 had no findings. Round 2 left M1 open; round 3 verified the deletion in `7cba23f`. The Goal restatement still narrows `./bin/dev test` and `ganda repo audit` onto CI and the host; that misread stays under `## Learnings` and was not raised as a finding, because this record lists every runfile under `tests/` and those gates belong to CI and the host audit node.
- Paths: `review/review-framework.md`, `review/round-3/general.md`, `review/round-3/merged.md`, `review/disposition.md`. Rounds 1 and 2 stay as written.

## Learnings

- Misread (review round 1): the Goal restatement's done condition says `./bin/dev build` and the new test file pass, with the full suite left to CI and the audit left to the host. The acceptance criteria require `./bin/dev build`, `./bin/dev test`, and `ganda repo audit` to pass. Results follow that narrower split. The presets, drop order, and `WindowWidth < 1` fallback are still what the task asked for.

## Parked

2026-12-05 at merge: PR #64 CI is red; refusing merge. check 'ci' (run 47497481829) concluded failure.

```text
ci	Run CI Pipeline	2026-12-05T08:09:32.5947888Z ===============================================================================
ci	Run CI Pipeline	2026-12-05T08:09:32.5948363Z   CI/CD Pipeline - Mode: Pr
ci	Run CI Pipeline	2026-12-05T08:09:32.5948792Z ===============================================================================
ci	Run CI Pipeline	2026-12-05T08:09:32.5949095Z 
ci	Run CI Pipeline	2026-12-05T08:09:32.6546867Z Build path changed: .githooks/Directory.Build.props. Full build.
ci	Run CI Pipeline	2026-12-05T08:09:32.6566664Z CI Pipeline: clean -> build -> verify-samples -> test
ci	Run CI Pipeline	2026-12-05T08:09:32.6567217Z 
ci	Run CI Pipeline	2026-12-05T08:09:32.6567999Z Step 1/4: Clean
ci	Run CI Pipeline	2026-12-05T08:09:34.4452034Z 
ci	Run CI Pipeline	2026-12-05T08:09:34.4452617Z Step 2/4: Build
ci	Run CI Pipeline	2026-12-05T08:09:34.8151734Z   Determining projects to restore...
ci	Run CI Pipeline	2026-12-05T08:09:35.3728664Z   Restored /home/runner/work/timewarp-terminal/timewarp-terminal/source/timewarp-terminal-layout/timewarp-terminal-layout.csproj (in 281 ms).
ci	Run CI Pipeline	2026-12-05T08:09:35.3730207Z   1 of 2 projects are up-to-date for restore.
ci	Run CI Pipeline	2026-12-05T08:09:38.6520138Z   timewarp-terminal -> /home/runner/work/timewarp-terminal/timewarp-terminal/source/timewarp-terminal/bin/Release/net11.0/TimeWarp.Terminal.dll
ci	Run CI Pipeline	2026-12-05T08:09:39.0123054Z   Successfully created package '/home/runner/work/timewarp-terminal/timewarp-terminal/msbuild/../artifacts/packages/TimeWarp.Terminal.2.0.0-beta.5.nupkg'.
ci	Run CI Pipeline	2026-12-05T08:09:39.0148831Z   Successfully created package '/home/runner/work/timewarp-terminal/timewarp-terminal/msbuild/../artifacts/packages/TimeWarp.Terminal.2.0.0-beta.5.snupkg'.
ci	Run CI Pipeline	2026-12-05T08:09:39.9749508Z   timewarp-terminal-layout -> /home/runner/work/timewarp-terminal/timewarp-terminal/source/timewarp-terminal-layout/bin/Release/net11.0/TimeWarp.Terminal.Layout.dll
ci	Run CI Pipeline	2026-12-05T08:09:40.2552449Z   Successfully created package '/home/runner/work/timewarp-terminal/timewarp-terminal/msbuild/../artifacts/packages/TimeWarp.Terminal.Layout.2.0.0-beta.5.nupkg'.
ci	Run CI Pipeline	2026-12-05T08:09:40.2553823Z   Successfully created package '/home/runner/work/timewarp-terminal/timewarp-terminal/msbuild/../artifacts/packages/TimeWarp.Terminal.Layout.2.0.0-beta.5.snupkg'.
ci	Run CI Pipeline	2026-12-05T08:09:40.2556797Z 
ci	Run CI Pipeline	2026-12-05T08:09:40.2557103Z Build succeeded.
ci	Run CI Pipeline	2026-12-05T08:09:40.2558565Z     0 Warning(s)
ci	Run CI Pipeline	2026-12-05T08:09:40.2558946Z     0 Error(s)
ci	Run CI Pipeline	2026-12-05T08:09:40.2562178Z 
ci	Run CI Pipeline	2026-12-05T08:09:40.2562479Z Time Elapsed 00:00:05.59
ci	Run CI Pipeline	2026-12-05T08:09:40.3455711Z 
ci	Run CI Pipeline	2026-12-05T08:09:40.3456402Z Step 3/4: Verify Samples
ci	Run CI Pipeline	2026-12-05T08:09:40.3468297Z   Verifying emoji-table-widget.cs...
ci	Run CI Pipeline	2026-12-05T08:09:44.2180979Z /home/runner/work/timewarp-terminal/timewarp-terminal/samples/emoji-table-widget.cs(11,1): error TWA0053: Comment is outside a Purpose, Design, or Open Questions region; why and constraints go in Design, history is git, and a restatement of the code is deleted
ci	Run CI Pipeline	2026-12-05T08:09:44.2184625Z /home/runner/work/timewarp-terminal/timewarp-terminal/samples/emoji-table-widget.cs(23,1): error TWA0053: Comment is outside a Purpose, Design, or Open Questions region; why and constraints go in Design, history is git, and a restatement of the code is deleted
ci	Run CI Pipeline	2026-12-05T08:09:44.2188015Z /home/runner/work/timewarp-terminal/timewarp-terminal/samples/emoji-table-widget.cs(43,1): error TWA0053: Comment is outside a Purpose, Design, or Open Questions region; why and constraints go in Design, history is git, and a restatement of the code is deleted
ci	Run CI Pipeline	2026-12-05T08:09:44.2190739Z /home/runner/work/timewarp-terminal/timewarp-terminal/samples/emoji-table-widget.cs(57,1): error TWA0053: Comment is outside a Purpose, Design, or Open Questions region; why and constraints go in Design, history is git, and a restatement of the code is deleted
ci	Run CI Pipeline	2026-12-05T08:09:44.2194306Z /home/runner/work/timewarp-terminal/timewarp-terminal/samples/emoji-table-widget.cs(70,1): error TWA0053: Comment is outside a Purpose, Design, or Open Questions region; why and constraints go in Design, history is git, and a restatement of the code is deleted
ci	Run CI Pipeline	2026-12-05T08:09:44.2197302Z /home/runner/work/timewarp-terminal/timewarp-terminal/samples/emoji-table-widget.cs(81,1): error TWA0053: Comment is outside a Purpose, Design, or Open Questions region; why and constraints go in Design, history is git, and a restatement of the code is deleted
ci	Run CI Pipeline	2026-12-05T08:09:44.2201051Z /home/runner/work/timewarp-terminal/timewarp-terminal/samples/emoji-table-widget.cs(93,1): error TWA0053: Comment is outside a Purpose, Design, or Open Questions region; why and constraints go in Design, history is git, and a restatement of the code is deleted
ci	Run CI Pipeline	2026-12-05T08:09:44.2204356Z /home/runner/work/timewarp-terminal/timewarp-terminal/samples/emoji-table-widget.cs(9,18): error TWA0023: Identifier 'terminal' must end with type stem 'TimeWarpTerminal' (the type name already names the role; qualify with a prefix if there are two of this type)
ci	Run CI Pipeline	2026-12-05T08:09:44.2345820Z 
ci	Run CI Pipeline	2026-12-05T08:09:44.2351007Z The build failed. Fix the build errors and run again.
ci	Run CI Pipeline	2026-12-05T08:09:44.6622298Z Sample verification failed: emoji-table-widget.cs
ci	Run CI Pipeline	2026-12-05T08:09:45.4568172Z ##[error]Process completed with exit code 1.
```
