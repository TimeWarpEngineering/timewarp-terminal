# Round 1 — general
**Date:** 2026-12-03
**Scope reviewed:** branch vs master: `table-widget.widths.cs` (new), `table-widget.layout.cs`, `table-widget.cs`, `table-column.cs`, `timewarp-terminal.csproj`, `Directory.Packages.props`, `readme.md`, `tests/table-widget-08-shrink-drop.cs`, and the existing table tests 04 and 07 for what they assert.

## Summary

The hand-written grow and shrink arithmetic is gone from `table-widget.layout.cs`. Widths now come from a two-pass Flexbox row in `table-widget.widths.cs`, and the drop loop, `Shrink`, and `DropPriority` follow the spec. The drop order (highest first, rightmost on a tie) is correct. Columns and Rows are not changed.

Three problems remain. (1) A table that fits the terminal no longer renders as it did when it has more than one Grow column, which breaks the "renders exactly as today" requirement and the old Grow contract. (2) The fallback shrink in a mixed table cuts `Shrink = false` columns while shrinkable columns stay above their floor. (3) The recorded gates leave out `./bin/dev test`, which the task's acceptance criteria require. There are also test and edge-case gaps.

The builder did not get new methods. Every other column option (`Grow`, `MinWidth`, `MaxWidth`, `TruncateMode`) also goes through `AddColumn(TableColumn)` with an initializer, and the readme example shows that form. I do not count this as a finding.

Targeted command, run once: `dotnet run --file /tmp/tw049-check/check.cs` (a scratch runfile outside the repo that references the core project). It checks the suspected fit-time width change in M1 and M6. Output: two Grow columns at width 80, with "a" and 30 "b", render 22 and 51 cells wide. Expand with three one-letter columns at width 23 renders 4, 5, 4.

## Issues

### Issue 1 — Severity: bug
- File: source/timewarp-terminal/widgets/table-widget.widths.cs:198
- Description: Grow columns now use flex-basis = natural width plus an equal share of the free space. The old code gave each Grow column `max(DefaultMin, MinWidth)` plus an equal share, so Grow columns came out almost the same width whatever their content. Example (targeted command): two Grow columns ("a" and 30 "b") at width 80 used to be 37 and 36 wide and are now 22 and 51. The table fits, so this breaks "A table that fits the terminal renders exactly as it does today" and "`Grow` … keep[s] [its] documented meaning". The old XML doc said "share remaining space evenly". The diff quietly rewords it to "share the free space evenly", and Results says "Existing table tests passed with no expectation changes", but `tests/table-widget-07-grow.cs` only checks total width for the two-Grow case (line 83), so it would not catch this. In overflow, Grow columns also now shrink with the other columns. Before, they held at their floor. Overflow is allowed to change, but neither Results nor the readme mentions it.
- Suggestion: Restore the old fit-time result. For example, give a Grow column flex-basis and min-width equal to its grow floor (`max(DefaultMinColumnWidth, MinWidth ?? DefaultMinColumnWidth)`). With equal flex-grow this reproduces floor plus an equal share, and it keeps the overflow behavior in `Should_keep_grow_column_natural_width_when_no_remaining_space`. Then add a test that pins per-column widths for two Grow columns with unequal content. If the Flexbox distribution is the intended product change, the alternative is to say so in Results and in the Grow XML doc and readme, and get the operator to sign off on it as a deliberate contract change.
- Status: open

### Issue 2 — Severity: bug
- File: source/timewarp-terminal/widgets/table-widget.widths.cs:55 (with :195 and :199)
- Description: The fallback runs whenever the first pass overflows, not only when every column is `Shrink = false`. It then sets every column's min-width to 0 and shrink to 1. That ignores `Shrink = false` and `MinWidth` for all columns together, and Flexbox weights shrink by basis. Mixed example: `Id` (`Shrink = false`, natural 30) and `Desc` (natural 100, `MinWidth = 20`) at width 50 with borders, so the container is 43. The first pass gives 30 + 20 = 50 > 43. The fallback shrinks by basis: `Id` ≈ 10, `Desc` ≈ 33. The no-shrink column is truncated while the shrinkable column stays 13 cells above its floor. That breaks the `Shrink` contract ("keeps the column at its natural width … when the table is too wide"). The fallback was meant to be a last resort.
- Suggestion: Escalate in stages. First keep shrinkable columns at their first-pass (floor) widths and let only the `Shrink = false` columns shrink to cover the rest, by setting min 0 and shrink 1 on those columns only. Drop the MinWidth floors only if the floors by themselves are still wider than the container. Add a test for the mixed case.
- Status: open

### Issue 3 — Severity: bug
- File: kanban/in-progress/049-size-table-columns-with-flexbox-and-add-no-shrink-and-drop-priority-columns/task.md:106
- Description: The task's `## Acceptance criteria` require that "`./bin/dev build` and `./bin/dev test` pass". The recorded gates list the build, the eight table test files, and the audit, with no full `./bin/dev test`. The restatement narrowed this to "each touched table test file passes" (see Learnings). The change gives core a new package dependency (`TimeWarp.Flexbox`) and bumps `TimeWarp.SourceGenerators` for every project. `TimeWarp.Terminal.Layout` puts tables inside flex items (readme example, lines 373–380), so layout tests that render tables are within reach of this change.
- Suggestion: Run `./bin/dev test` and record the result under `### How to validate` → Gates.
- Status: open

### Issue 4 — Severity: suggestion
- File: tests/table-widget-08-shrink-drop.cs:46
- Description: `Should_drop_highest_priority_first` uses `PriorityTable(dropB: 1, dropC: 5)`. The higher priority is also the rightmost column, so an implementation that ignored priority and always dropped the rightmost column would pass. The checklist requires a test for "drop order by priority". As written, this test only checks position.
- Suggestion: Use `PriorityTable(dropB: 5, dropC: 1)` (or add that case) and assert that B is gone and C is still shown.
- Status: open

### Issue 5 — Severity: suggestion
- File: source/timewarp-terminal/widgets/table-widget.widths.cs:28
- Description: The whole table now silently renders `[]` in two cases. (a) The chrome alone is wider than the terminal (line 35). For example, 10 bordered columns need 31 cells of overhead, so a 30-column terminal prints nothing, where the old code printed an overflowing table. (b) Every column has a `DropPriority` and all of them get dropped (line 28). Separately, the fallback plus `RemoveExcessCells` (line 321) can take a non-droppable column to width 0, and the renderer then hides it as if it had been dropped. No XML doc, readme text, or test covers any of these.
- Suggestion: Decide on the behavior and pin it. Possible approaches: keep at least one column; never take a non-droppable column below one cell (where the marker renders); or keep the old overflow render when chrome by itself cannot fit. Document the result on `Render` or `DropPriority` and add a test.
- Status: open

### Issue 6 — Severity: nit
- File: source/timewarp-terminal/widgets/table-widget.widths.cs:197
- Description: Expand now puts the remainder cells where Yoga's edge rounding puts them, not on the leftmost columns. Targeted command: three one-letter columns with `.Expand()` at width 23 render 4, 5, 4, where the old code gave 5, 4, 4. It is one cell, but it is a fitting table that renders differently from today.
- Suggestion: If M1 is fixed by moving grow distribution out of the flex pass, handle Expand the same way. Otherwise note it in Results.
- Status: open
