# Round 2 — merged findings
**Date:** 2026-12-03
**Sources:** general
**Scope:** fix delta `e4041b3..e4ff517` and the updated `task.md` record

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 3 | 1 |
| suggestion | 0 | 3 | 0 |
| nit | 0 | 1 | 0 |

## Carried from round 1

| ID | Severity | Status | Re-verification |
|----|----------|--------|-----------------|
| M1 | bug | fixed | Grow basis = min = `GrowFloor`, `PlaceRemainderLeft`. Test pins 37 and 36 at width 80. Matches master's arithmetic. |
| M2 | bug | fixed | HoldFloors pass. Test pins 23 and 20 at width 50. |
| M3 | bug | wontfix | Accepted. CI `dev workflow` runs the full `TestCommand` (`tools/dev-cli/endpoints/workflow.cs:151`), and the walk merges only on green CI. |
| M4 | suggestion | fixed | Priority 5 on B and 1 on C. B drops and C stays. |
| M5 | suggestion | fixed | Keeps one column, at least one cell per column, renders no lines otherwise. Documented, three tests. |
| M6 | nit | fixed | Left remainder for Expand. Test pins 5, 4, 4 at width 23. |

## Issues

### M7 — Severity: bug — Status: fixed
- File: source/timewarp-terminal/widgets/table-widget.widths.cs:279
- Description: A column with `Grow = true, Shrink = false` gets basis = min = grow floor in the Fit pass, whatever its `Shrink` setting. When the other columns overflow, it is truncated to that floor (2 cells) while a shrinkable neighbor stays far above its own floor. This breaks the `Shrink` contract ("keeps the column at its natural width … while a shrinkable column can still narrow to its floor"), and the `Grow` and `Shrink` remarks now contradict each other for this combination. The M1 fix introduced this regression: before it, the column kept its natural width. No test covers the combination.
- Suggestion: For Grow + Shrink=false in the Fit pass, set the minimum to `Max(GrowFloor, natural)` (natural capped by `MaxWidth`) and keep the basis at the floor. Reconcile the `Grow` and `Shrink` remarks and the readme. Add a test with a wide shrinkable neighbor.
- Source: general
- Disposition notes: The fit pass keeps the basis at the grow floor and sets the minimum to the larger of that floor and the natural width. `Should_keep_grow_no_shrink_column_at_natural_width_beside_a_wide_neighbor` pins 30 and 30 at width 67. `Should_keep_the_even_grow_split_when_no_shrink_natural_width_fits_in_the_share` pins 37 and 36 at width 80. The `Grow` and `Shrink` remarks and the readme describe the combination.

### M8 — Severity: suggestion — Status: fixed
- File: source/timewarp-terminal/widgets/table-widget.widths.cs:251
- Description: DropFloors resets the basis to the natural width and shrinks by `flex-shrink × basis`, so the layout jumps at the HoldFloors-to-DropFloors boundary. Id (no-shrink, 30 cells) beside Desc (`MinWidth = 20`, 100 cells): width 28 gives Id 1 and Desc 20, and width 27 gives Id 5 and Desc 15. On a narrower terminal the no-shrink column gets wider and the shrinkable column falls below its floor. That goes against the staged order the docs describe.
- Suggestion: Continue from the HoldFloors result. Either hold no-shrink columns at one cell and shrink only the floors (basis = floor, min = 1), or use basis = floor for shrinkable columns and 1 for no-shrink columns. Add a test that walks the width down across the boundary and checks that no column gets wider as the terminal narrows.
- Source: general
- Disposition notes: The last pass holds each no-shrink column at one cell and shrinks only the shrinkable floors. `Should_not_widen_a_column_when_the_terminal_crosses_the_floor_boundary` walks width 50 down to 9, pins 1 and 20 at width 28 and 1 and 19 at width 27, and checks that neither column gets wider.

## Evidence

- No screenshots were listed under `evidence/` for this task. None were viewed.
- One targeted command: `(cd /tmp && dotnet run --file /tmp/tw049-check2/check.cs)`. This is a scratch runfile outside the repo that references the core project. It checked the two suspected behaviors behind M7 and M8. Output:
  - M7: Name (`Grow = true, Shrink = false`, 30 cells) beside Desc (shrinkable, 100 cells) at width 67 rendered `│ n… │ ddd…(57)… │`. Name was 2 cells and Desc was 58.
  - M8: Id (no-shrink) beside Desc (`MinWidth = 20`) rendered Id 1 and Desc 20 at width 28, and Id 5 and Desc 15 at width 27.
- No build, full test run, audit, or hook was run. The recorded gates in `task.md` cover the round-2 tests (expand 7/7, grow 10/10, shrink-drop 11/11, build, audit).

## Duplicates / conflicts

- There was a single reviewer, so there are no duplicates. M7 and M8 are separate defects in different passes (Fit and DropFloors), each with its own fix.
