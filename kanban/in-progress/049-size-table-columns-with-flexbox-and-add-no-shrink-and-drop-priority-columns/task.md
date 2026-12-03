# Size table columns with Flexbox and add no-shrink and drop-priority columns

## Goal (implementer restatement)

Column widths come from one TimeWarp.Flexbox row, not the hand-written grow and shrink arithmetic. Each column's flex-basis is its natural content width, its min-width is the shrink floor, and its max-width is `MaxWidth` when that is set. `Grow` and `Expand` map to flex-grow. A new `Shrink` flag, default true, maps to flex-shrink; false holds the natural width, still capped by `MaxWidth`. A new `DropPriority` removes whole columns before any shrinking, highest value first and the rightmost on a tie, until the rest fit at their natural widths or nothing droppable remains. A dropped column stays in `Columns` and `Rows` and shows again on a wider render. The rendered width never exceeds the terminal. When every remaining column refuses to shrink, those columns shrink anyway. A table that already fits renders as it does today.

Acceptance criteria:

- A narrow render keeps no-shrink columns whole, omits droppable columns in priority order, and stays within the terminal width. The same table at a wide width shows every column.
- No proportional shrink loop remains in `table-widget.layout.cs`.
- `./bin/dev build` passes, each touched table test file passes, and `ganda repo audit` passes.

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

## Results

Column widths come from one TimeWarp.Flexbox row in `table-widget.widths.cs`. `Shrink = false` holds a column at its natural width, and `DropPriority` removes whole columns, highest value first and the rightmost on a tie, before any column is truncated. Dropped columns stay in `Columns` and `Rows` and return on a wider render. When every remaining column refuses to shrink, they shrink anyway so the table stays within the terminal width. The width calculation moved out of `table-widget.layout.cs` because that file crossed the 500-line cap. Existing table tests passed with no expectation changes: the asserted shrink and grow cases match Flexbox, which shares free space on top of each column's basis. The dev-only `TimeWarp.SourceGenerators` pin moved to 1.0.0-beta.18 so the currency check passes.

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

Expect: build passes. Basic 10/10, borders 6/6, styling 11/11, expand 6/6, shrink 16/16, emoji 3/3, grow 9/9, shrink-drop 6/6. A no-shrink column of width 5 stays whole beside a truncated neighbor. Priority 5 drops before priority 1, and equal priorities drop the rightmost column. That column is back at width 80, and `Columns` and `Rows` still hold it after the narrow render. Two `Shrink = false` columns at width 20 stay inside the terminal and show an ellipsis. Audit passes.

Gates:

- `./bin/dev build` — pass, 0 warnings, 0 errors (rerun after the SourceGenerators pin bump also passed)
- `dotnet run --file tests/table-widget-01-basic.cs` — pass, 10/10
- `dotnet run --file tests/table-widget-02-borders.cs` — pass, 6/6
- `dotnet run --file tests/table-widget-03-styling.cs` — pass, 11/11
- `dotnet run --file tests/table-widget-04-expand.cs` — pass, 6/6
- `dotnet run --file tests/table-widget-05-shrink.cs` — pass, 16/16
- `dotnet run --file tests/table-widget-06-emoji.cs` — pass, 3/3
- `dotnet run --file tests/table-widget-07-grow.cs` — pass, 9/9
- `dotnet run --file tests/table-widget-08-shrink-drop.cs` — pass, 6/6
- `ganda repo audit` — first run exit 0, 41 passed, 0 failed, 1 warning (`vscode-window-icon`, gitignored `.vscode/settings.json` missing). `ganda repo audit --fix --checks vscode-window-icon` wrote that local file. The commit attest then failed `package-pin-currency` (`TimeWarp.SourceGenerators` 1.0.0-beta.17 behind 1.0.0-beta.18) and `runfile-executable` (the new test file). Pin bumped, test file marked executable. Final `ganda repo audit`: pass, 42 passed, 0 failed, 0 warnings

## Session

- Implementation: Flexbox column widths, Shrink, and DropPriority (2026-12-03)
- Boy scout: `ganda repo audit --fix --checks vscode-window-icon` wrote gitignored `.vscode/settings.json`. Nothing to commit for that file.
- Boy scout: `TimeWarp.SourceGenerators` pin moved from 1.0.0-beta.17 to 1.0.0-beta.18 so `package-pin-currency` passes. `tests/table-widget-08-shrink-drop.cs` is executable so `runfile-executable` passes.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-03T06:55:01Z

## Acceptance criteria

- A table with fixed, growing, and droppable columns rendered at a narrow width shows the
  no-shrink columns whole, omits droppable columns in priority order, and never exceeds
  the terminal width.
- The same table at a wide width shows every column.
- No hand-written proportional shrink loop remains in `table-widget.layout.cs`.
- `./bin/dev build` and `./bin/dev test` pass, and `ganda repo audit` passes.

## Notes

- This adds public API to a 2.0.0-beta package. No version bump in this task; the release
  is a separate task.
- Follow-up in timewarp-ganda (not this task): its tables, `ganda nuget outdated` first,
  set `Shrink = false` on the identifying columns and a `DropPriority` on the rest, after
  a Terminal release carries this change.
- why: Steven 2026-12-03, "would be nice to have some columns fixed some could disappear",
  and "Why are we so afraid of pulling in another repo that we control?"
