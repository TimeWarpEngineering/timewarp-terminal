# Round 3 — merged findings
**Date:** 2026-12-03
**Sources:** general
**Scope:** fix delta `e4ff517..258140e` and the updated `task.md` record

## Counts

Final counts across all rounds:

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 4 | 1 |
| suggestion | 0 | 4 | 0 |
| nit | 0 | 1 | 0 |

## Carried from prior rounds

| ID | Severity | Status | Re-verification |
|----|----------|--------|-----------------|
| M1 | bug | fixed | Verified in round 2. The even split still holds after this delta: the test at width 80 still expects 37 and 36, and a new variant checks the same split with `Shrink = false`. |
| M2 | bug | fixed | Verified in round 2. HoldFloors did not change in this delta. |
| M3 | bug | wontfix | Accepted in round 2. CI runs the full suite, and the walk merges only when CI is green. |
| M4 | suggestion | fixed | Verified in round 2. The drop logic did not change in this delta. |
| M5 | suggestion | fixed | Verified in round 2. The no-lines guard did not change in this delta. |
| M6 | nit | fixed | Verified in round 2. `PlaceRemainderLeft` still puts the extra cells on the left. The new check that keeps each column at or above its minimum does not affect the Expand case, because an Expand column's minimum is at most its basis. |
| M7 | bug | fixed | In the Fit pass, a column with `Grow = true` and `Shrink = false` has minimum = `Max(GrowFloor, natural)`, and natural is already capped by `MaxWidth`. `PlaceRemainderLeft` gives up the even split when it would put a column under its minimum. The test at width 67 expects 30 and 30, and the even-split test at width 80 expects 37 and 36. The remarks, the Design regions, and the readme all describe this case. |
| M8 | suggestion | fixed | In DropFloors, no-shrink columns stay fixed at one cell, and shrinkable columns use their floor as the basis with a minimum of 1. The width-walk test runs from 50 down to 9, checks 1/20 at width 28 and 1/19 at width 27, and asserts that no column gets wider. |

## Issues

No new findings.

## Evidence

- No screenshots were listed under `evidence/` for this task. None were viewed.
- No commands were run. The widths were traced by hand against the Flexbox basis, minimum, and shrink settings (see `general.md`). The recorded gates in `task.md` are grow 12/12, shrink-drop 12/12, the other table files passing, build passing, and audit passing (42 passed). They cover the three new tests.

## Duplicates / conflicts

- There was a single reviewer, so there are no duplicates.
