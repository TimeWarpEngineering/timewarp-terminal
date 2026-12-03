# Size table columns with Flexbox and add no-shrink and drop-priority columns

## Goal (implementer restatement)

Column widths come from one TimeWarp.Flexbox row. A Grow column's basis is its floor (the larger of the default minimum and `MinWidth`). When that column may shrink, the minimum is the same floor, and several Grow columns share the remaining cells evenly, with extra cells on the left. When it may not shrink, the basis stays at the floor and the minimum is the larger of the floor and the natural width, already capped by `MaxWidth`. The column then keeps that natural width while a shrinkable neighbor is still above its own floor, and the even split is unchanged when the natural width fits inside the share. Other columns use their natural width as the basis, capped by `MaxWidth`. `Shrink = false` holds that natural width while a shrinkable column can still narrow to its floor. If the row is still too wide, shrinkable columns stay at their floors and the no-shrink columns shrink down to one cell. If the floors themselves do not fit, the next pass continues from there: no-shrink columns stay at one cell, and only the shrinkable columns narrow below their floors, down to one cell. A narrower terminal does not make a column wider across that boundary. `DropPriority` removes whole columns before that shrinking, highest value first and the rightmost on a tie, and always leaves one column. A dropped column stays in `Columns` and `Rows` and shows again on a wider render. The rendered width never exceeds the terminal. When the border and padding alone are wider than the terminal, or one cell per remaining column does not fit, the table renders no lines.

Acceptance criteria:

- A narrow render keeps a no-shrink column whole while a shrinkable neighbor can absorb the overflow, omits droppable columns in priority order rather than position order, leaves at least one column, and stays within the terminal width. The same table at a wide width shows every column.
- Two Grow columns with unequal content that fit the terminal share from their floors. At width 80, columns of "a" and 30 "b" are 37 and 36 cells. The same split holds when the wider column also has `Shrink = false` and its 30 cells fit inside that share.
- A Grow column with `Shrink = false` and 30 cells of content, beside a shrinkable column of 100 cells, stays 30 cells wide at width 67 while the neighbor is still above its floor.
- A mixed overflow shrinks the no-shrink column only after the shrinkable column is at its floor. Walking the width down across that boundary, from the held floors into the last pass, does not make either column wider. At width 28 the columns are 1 and 20; at width 27 they are 1 and 19.
- No proportional shrink loop remains in `table-widget.layout.cs`.
- `./bin/dev build` passes, each touched table test file passes, and `ganda repo audit` passes. The full `./bin/dev test` stays on CI.

## Description

A table that is wider than the terminal shrinks every non-grow column proportionally.
With many columns the result is unreadable: `ganda nuget outdated` at a normal width
prints cells such as `Time...`, `1....`, `S...`, `nu...`. A column cannot say "never
shrink me", and no column can be removed to make room for the others.

The column widths are computed by about 500 lines of hand-written grow and shrink
arithmetic in `source/timewarp-terminal/widgets/table-widget.layout.cs`. TimeWarp.Flexbox
already does that job: it is our package, a 139 KB assembly with no dependencies, and
`TimeWarp.Terminal.Layout` in this repo already ships on it.

Replace the hand-written column width calculation with a Flexbox row, and add two
per-column options: a no-shrink flag and a drop priority.

## Requirements

### Flexbox for column widths

- `source/timewarp-terminal/timewarp-terminal.csproj` references `TimeWarp.Flexbox`
  directly. The pin already exists in `Directory.Packages.props`. Core stays
  `IsAotCompatible`.
- Each column is one flex item in a single row whose width is the terminal width minus
  border and separator overhead:
  - `flex-basis` is the column's natural content width (widest header or cell, visible
    width, as today).
  - `min-width` is `MinWidth`, or the default minimum column width.
  - `max-width` is `MaxWidth` when set.
  - `Grow = true` maps to `flex-grow`.
  - A column shrinks (`flex-shrink` above 0) unless it is marked no-shrink.
- Widths are whole terminal cells and the columns plus overhead never exceed the terminal
  width. `source/timewarp-terminal-layout/layout-engine.cs` documents the rounding problem
  (grow items with unequal ratios stop tiling on a cell grid) and its two-pass answer
  with `PointScaleFactor = 1`. Use the same approach. Do not make core depend on
  `TimeWarp.Terminal.Layout`; that package references core.
- `Expand`, `Grow`, `MinWidth`, `MaxWidth`, and `TruncateMode` keep their documented
  meaning. A table that fits the terminal renders exactly as it does today.

### No-shrink columns

- `TableColumn` gets a `Shrink` property, default `true`. `Shrink = false` keeps the
  column at its natural width (still capped by `MaxWidth`) when the table is too wide.
- The fluent table builder exposes the same option.

### Drop priority

- `TableColumn` gets a nullable `DropPriority` integer, default `null` (never dropped).
- When the table does not fit, columns are removed whole before any column is truncated:
  the highest `DropPriority` value goes first, one column at a time, until the remaining
  columns fit at their natural widths or no droppable column is left. Ties drop the
  rightmost column first.
- After dropping stops, any remaining overflow is handled by shrinking and truncation as
  usual.
- A dropped column is absent from the header, every row, and the borders. Row data is not
  mutated: `Columns` and `Rows` still report everything, and a wider render shows the
  column again.
- If every column is no-shrink and none can be dropped, the table still must not exceed
  the terminal width: fall back to shrinking, and say so in the XML doc of `Shrink`.

## Checklist

- [x] Reference `TimeWarp.Flexbox` from the core project
- [x] Replace the grow and shrink arithmetic in `table-widget.layout.cs` with a Flexbox row
- [x] Add `TableColumn.Shrink` and the builder option
- [x] Add `TableColumn.DropPriority`, the builder option, and the drop loop
- [x] Keep the existing table tests passing (`tests/table-widget-01-basic.cs` through `tests/table-widget-07-grow.cs`); where a shrink result changes by a cell because Flexbox distributes differently, update the expectation and name the reason in Results
- [x] Add tests: no-shrink column keeps its width; drop order by priority and by position on a tie; dropped column returns at a wider width; all-no-shrink fallback stays within the terminal width
- [x] Document `Shrink` and `DropPriority` in `readme.md` beside `TruncateMode`
- [x] Update the `#region Purpose` / `#region Design` notes in `table-widget.layout.cs`
- [x] Review round 1: Grow shares from its floor, shrink escalates in stages, drop leaves one column, and the narrow edges are tested
- [x] Review round 3: Grow with Shrink false holds its natural width in the fit pass, and the last pass continues from the held floors

## Results

Column widths come from one TimeWarp.Flexbox row. A Grow column's basis is its floor, so several Grow columns that fit the terminal share the remaining cells evenly, with extra cells on the left. Grow with `Shrink = false` keeps that floor basis and raises the minimum to the natural width, so the column stays at its natural width while a shrinkable neighbor is still above its floor. The even split is unchanged when that natural width fits inside the share. `Shrink = false` holds the natural width until every shrinkable column is at its floor, and only then do the no-shrink columns shrink to one cell. When the floors themselves do not fit, those no-shrink columns stay at one cell and only the shrinkable columns narrow below their floors, so a narrower terminal does not make a column wider. `DropPriority` removes whole columns first, highest value first and the rightmost on a tie, and always leaves one column. Dropped columns stay in `Columns` and `Rows` and return on a wider render. When the border and padding alone are wider than the terminal, or one cell per remaining column does not fit, the table renders no lines. The dev-only `TimeWarp.SourceGenerators` pin is 1.0.0-beta.18. Review round 1: M1, M2, M4, M5, and M6 are fixed. M3 is wontfix because this node does not run `./bin/dev test` with no file argument; CI runs that suite. Review round 2: M7 and M8 are fixed.

### Review disposition

- Rounds: 3, each with a single general reviewer (Claude Code, claude-opus-5-5). Effort 3, 3, then 2.
- Final counts: bug 4 fixed and 1 wontfix (M3), suggestion 4 fixed, nit 1 fixed, none open.
- Disposition: `accepted-exceptions`. M3 is wontfix because CI runs the full `./bin/dev test` suite and the walk merges only when CI is green. Each touched table test file passed locally.
- Round 3 confirmed M7 and M8 fixed (delta `e4ff517..258140e`) and raised no new findings.
- Paths: `review/review-framework.md`, `review/round-3/merged.md` (last ledger), `review/disposition.md`.

### How to validate

Smoke:

```bash
./bin/dev build
dotnet run --file tests/table-widget-01-basic.cs
dotnet run --file tests/table-widget-02-borders.cs
dotnet run --file tests/table-widget-03-styling.cs
dotnet run --file tests/table-widget-04-expand.cs
dotnet run --file tests/table-widget-05-shrink.cs
dotnet run --file tests/table-widget-06-emoji.cs
dotnet run --file tests/table-widget-07-grow.cs
dotnet run --file tests/table-widget-08-shrink-drop.cs
ganda repo audit
```

Expect: build passes. Basic 10/10, borders 6/6, styling 11/11, expand 7/7, shrink 16/16, emoji 3/3, grow 12/12, shrink-drop 12/12. Two Grow columns of "a" and 30 "b" at width 80 are 37 and 36 cells, including when the wider column has `Shrink = false`. A Grow column with `Shrink = false` and 30 cells, beside a shrinkable column of 100 cells, is 30 and 30 at width 67. Three expanded one-cell columns at width 23 are 5, 4, and 4. A no-shrink column of width 30 beside a shrinkable column with floor 20, at width 50, is 23 and 20. The same table is 1 and 20 at width 28 and 1 and 19 at width 27, and neither column gets wider as the width walks from 50 down to 9. Priority 5 on the middle column drops that column and keeps the right-hand priority 1 column. A terminal narrower than one droppable column's natural width still shows that last column, shrunk. Width 3 and width 8 with two no-shrink columns render no lines. Width 9 keeps both columns at one cell. Audit passes. `./bin/dev test` with no file argument is CI, not this node.

Gates:

- `./bin/dev build` — pass, 0 warnings, 0 errors
- `dotnet run --file tests/table-widget-01-basic.cs` — pass, 10/10
- `dotnet run --file tests/table-widget-02-borders.cs` — pass, 6/6
- `dotnet run --file tests/table-widget-03-styling.cs` — pass, 11/11
- `dotnet run --file tests/table-widget-04-expand.cs` — pass, 7/7
- `dotnet run --file tests/table-widget-05-shrink.cs` — pass, 16/16
- `dotnet run --file tests/table-widget-06-emoji.cs` — pass, 3/3
- `dotnet run --file tests/table-widget-07-grow.cs` — pass, 12/12
- `dotnet run --file tests/table-widget-08-shrink-drop.cs` — pass, 12/12
- `ganda repo audit` — pass, 42 passed, 0 failed, 0 warnings

## Session

- Implementation: Flexbox column widths, Shrink, and DropPriority (2026-12-03)
- Boy scout: `ganda repo audit --fix --checks vscode-window-icon` wrote gitignored `.vscode/settings.json`. Nothing to commit for that file.
- Boy scout: `TimeWarp.SourceGenerators` pin moved from 1.0.0-beta.17 to 1.0.0-beta.18 so `package-pin-currency` passes. `tests/table-widget-08-shrink-drop.cs` is executable so `runfile-executable` passes.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-03T06:55:01Z
- Review oracle round 1: reviewer general (Claude Code, claude-opus-5-5, headless), effort 3, turn cap 200, session id not exposed. 6 open findings (3 bug, 2 suggestion, 1 nit): M1 through M6 in `review/round-1/merged.md`. No disposition yet; a fix pass is needed — 2026-12-03
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 08e954a3-d798-4072-8118-24b06d1a2369, max-turns 200, artifacts general.md, merged.md — 2026-12-03T06:58:52Z
- Fix pass (implement-fix-2): Grow floors, staged shrink, keep-one-column, and the left remainder. M3 left wontfix because the walk forbids `./bin/dev test` with no file argument on this node (2026-12-03)
- Review oracle round 2: reviewer general (Claude Code, claude-opus-5-5, headless), effort 3, turn cap 200, session id not exposed. Delta `e4041b3..e4ff517`. Round-1 M1, M2, M4, M5, M6 verified fixed, M3 wontfix accepted. 2 new open findings: M7 (bug, Grow + Shrink=false truncated to the grow floor) and M8 (suggestion, the DropFloors pass jumps at the boundary), in `review/round-2/merged.md`. A fix pass is needed — 2026-12-03
- Fix pass (implement-fix-3): Grow with Shrink false holds its natural width in the fit pass, and the last pass keeps no-shrink columns at one cell while only the floors narrow (2026-12-03)
- Review oracle round 3: reviewer general (Claude Code, claude-opus-5-5, headless), effort 2, turn cap 120, session id not exposed. Delta `e4ff517..258140e`. M7 and M8 verified fixed by tracing the widths by hand; no commands run. No new findings. Disposition `accepted-exceptions` (M3 wontfix), 0 open — 2026-12-03

## Learnings

- Misread (review round 1): the restatement's acceptance criteria say "each touched table test file passes". The task's `## Acceptance criteria` require `./bin/dev test` to pass, so the full test run was never recorded (M3). The restatement also says "A table that fits already renders as it does today" while mapping Grow to flex-grow on a natural basis, and that mapping changes how width is split between several Grow columns that fit (M1).
- M3 stays wontfix on this node: the implement oracle forbids `./bin/dev test` with no file argument, and CI runs that suite.
- Misread (review round 2): a Grow column whose minimum is always the floor ignores `Shrink = false` and truncates that column while a shrinkable neighbor is still above its floor (M7). The last pass restarting from the natural width makes the no-shrink column wider on a narrower terminal (M8).

## Acceptance criteria

- A table with fixed, growing, and droppable columns rendered at a narrow width shows the
  no-shrink columns whole, omits droppable columns in priority order, and never exceeds
  the terminal width.
- The same table at a wide width shows every column.
- No hand-written proportional shrink loop remains in `table-widget.layout.cs`.
- `./bin/dev build` and `./bin/dev test` pass, and `ganda repo audit` passes.

## Review

- Round 1: M1, M2, M4, M5, M6 fixed. M3 wontfix — the implement node does not run `./bin/dev test` with no file argument; CI does. See `review/round-1/merged.md`.
- Round 2: M7 and M8 fixed in the fix pass. See `review/round-2/merged.md`.
- Round 3: Done
## Notes

- This adds public API to a 2.0.0-beta package. No version bump in this task; the release
  is a separate task.
- Follow-up in timewarp-ganda (not this task): its tables, `ganda nuget outdated` first,
  set `Shrink = false` on the identifying columns and a `DropPriority` on the rest, after
  a Terminal release carries this change.
- why: Steven 2026-12-03, "would be nice to have some columns fixed some could disappear",
  and "Why are we so afraid of pulling in another repo that we control?"
