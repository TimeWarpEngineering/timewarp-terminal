# Size table columns with Flexbox and add no-shrink and drop-priority columns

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

- [ ] Reference `TimeWarp.Flexbox` from the core project
- [ ] Replace the grow and shrink arithmetic in `table-widget.layout.cs` with a Flexbox row
- [ ] Add `TableColumn.Shrink` and the builder option
- [ ] Add `TableColumn.DropPriority`, the builder option, and the drop loop
- [ ] Keep the existing table tests passing (`tests/table-widget-01-basic.cs` through `tests/table-widget-07-grow.cs`); where a shrink result changes by a cell because Flexbox distributes differently, update the expectation and name the reason in Results
- [ ] Add tests: no-shrink column keeps its width; drop order by priority and by position on a tie; dropped column returns at a wider width; all-no-shrink fallback stays within the terminal width
- [ ] Document `Shrink` and `DropPriority` in `readme.md` beside `TruncateMode`
- [ ] Update the `#region Purpose` / `#region Design` notes in `table-widget.layout.cs`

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
