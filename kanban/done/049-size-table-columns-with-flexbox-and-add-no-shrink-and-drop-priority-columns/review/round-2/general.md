# Round 2 — general
**Date:** 2026-12-03
**Scope reviewed:** fix delta `e4041b3..e4ff517` (`table-widget.widths.cs`, new `table-widget.widths.cells.cs`, `table-column.cs` XML docs, `readme.md`, tests 04, 07, 08), plus the updated `task.md` `## Results` and `### How to validate`.

## Summary

The fix pass resolves the round-1 findings. Grow columns now start from their floor and split the rest evenly, with extra cells on the left (37 and 36 at width 80). Shrinking now goes in three passes: Fit, then HoldFloors (shrinkable columns held at their floors, only no-shrink columns shrink), then DropFloors (every column may go down to one cell). Dropping always leaves one column, and the narrow edge cases have tests. The recorded gates cover the new tests: expand 7/7, grow 10/10, shrink-drop 11/11, build and audit pass. Two new problems come from the fix itself. A column with both `Grow = true` and `Shrink = false` is now truncated down to its grow floor while a shrinkable neighbor stays far above its own floor. And the DropFloors pass uses the natural width as the flex basis, so making the terminal one cell narrower can make the no-shrink column wider and push the shrinkable column below its floor.

## Prior findings re-verified

- M1 fixed: `AssignSlot` Fit branch gives Grow columns basis = min = `GrowFloor`. `PlaceRemainderLeft` splits the surplus evenly with the extra cell on the left. Pinned by `Should_share_remaining_space_from_the_grow_floor` (37, 36). This matches the old master arithmetic (`growMin + per + (index < remainder)`).
- M2 fixed: the HoldFloors pass sets shrinkable columns to basis = min = floor with shrink 0, and no-shrink columns to min 1 with shrink 1. Pinned by `Should_shrink_the_no_shrink_column_only_after_the_floor_is_held` (23, 20).
- M3 wontfix accepted: CI's `dev workflow` runs the full `TestCommand` (`tools/dev-cli/endpoints/workflow.cs:151`), and the walk's merge waits for green CI.
- M4 fixed: priorities 5 on B and 1 on C. B drops and C stays.
- M5 fixed: `SelectVisibleColumns` stops at one column. `containerWidth < visible.Count` and `TrimToContainer` keep every column at one cell or more. Three tests, and the behavior is documented on `Shrink`, `DropPriority`, and in the readme.
- M6 fixed: `PlaceRemainderLeft` covers Expand columns as well. Pinned at width 23 (5, 4, 4).

## Issues

### Issue 1 — Severity: bug
- File: source/timewarp-terminal/widgets/table-widget.widths.cs:279 (`AssignSlot` Fit branch for `column.Grow`)
- Description: In the Fit pass a Grow column gets basis = min = `GrowFloor` (2 by default) no matter what `Shrink` is set to. When the other columns already overflow, the Grow column gets no free space and stays at that floor. A `Grow = true, Shrink = false` column is then truncated to two cells while a shrinkable neighbor stays far above its floor. HoldFloors never runs because the Fit pass already fits. This breaks the `Shrink` contract in the XML doc, the readme, and the restatement: "`false` keeps the column at its natural width … while a shrinkable column can still narrow to its floor". Before the round-2 fix, the Grow basis was the natural width with shrink 0, so the column kept its 30 cells. The M1 fix introduced this regression. The `Grow` remark ("The column stays at that floor while other shrinkable columns give up space") now contradicts the `Shrink` remark for this combination, and no test covers Grow + Shrink=false. Grow + Shrink=false is a likely setup for the planned ganda follow-up: an identifying "Package" column that takes spare width and is never truncated.
- Evidence (targeted command, see merged.md): a Name column (`Grow = true, Shrink = false`, 30 cells of content) beside a Desc column (shrinkable, 100 cells of content, default floor) at width 67 rendered Name = 2 cells (`n…`) and Desc = 58 cells.
- Suggestion: For a Grow column with `Shrink = false`, set the Fit-pass minimum to `Max(GrowFloor, natural)`, with natural already capped by `MaxWidth`. Keep the basis at the floor so an even split among Grow columns is unchanged when the column fits. HoldFloors already handles that column as no-shrink. Reconcile the `Grow` and `Shrink` remarks and the readme for the combination. Add a test: Grow + Shrink=false next to a wide shrinkable column keeps its natural width while the neighbor is above its floor.
- Status: open

### Issue 2 — Severity: suggestion
- File: source/timewarp-terminal/widgets/table-widget.widths.cs:251 (`AssignSlot` DropFloors branch)
- Description: DropFloors resets every non-Grow basis to the natural width and shrinks all columns by `flex-shrink × basis`. The pass before it, HoldFloors, had shrinkable columns at their floor and no-shrink columns at the leftover width. So one cell less terminal width can change the layout sharply, in the wrong direction. Id (no-shrink, 30 cells) beside Desc (`MinWidth = 20`, 100 cells): at width 28 the result is Id 1 and Desc 20. At width 27 it is Id 5 and Desc 15. The no-shrink column gains 4 cells on a narrower terminal, and the shrinkable column drops 5 cells below its floor while the no-shrink column sits above one cell. That contradicts the staged order the docs describe: no-shrink columns give way after the floors are held. The narrow range where this happens is real for small panes and has no test.
- Suggestion: Make DropFloors continue from the HoldFloors result. For example, hold no-shrink columns at one cell and shrink only the shrinkable floors (basis = floor, min = 1). Or use basis = floor for shrinkable columns and basis = 1 for no-shrink columns. Add a test that walks the width down across the HoldFloors-to-DropFloors boundary and checks that no column gets wider as the terminal narrows.
- Status: open
