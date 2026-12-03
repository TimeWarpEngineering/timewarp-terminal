# Round 3 — general
**Date:** 2026-12-03
**Scope reviewed:** fix delta `e4ff517..258140e` (product files: `table-widget.widths.cs`, `table-widget.widths.cells.cs`, `table-column.cs`, `readme.md`, `tests/table-widget-07-grow.cs`, `tests/table-widget-08-shrink-drop.cs`) and the updated `task.md` record.

## Summary

The delta fixes round-2 M7 and M8. In the Fit pass, a Grow column with `Shrink = false` keeps its basis at the grow floor and its minimum is the larger of that floor and the natural width. Natural is already capped by `MaxWidth` in `MeasureNaturalWidths`, so the minimum cannot go above the maximum. `PlaceRemainderLeft` now gives up the even split when it would put a column under its minimum. In the DropFloors pass, no-shrink columns stay fixed at one cell, and shrinkable columns start from their floor (not their natural width) and can narrow to one cell. This continues from where HoldFloors stopped, so a column does not get wider when the terminal gets one cell narrower. The docs (`Grow` and `Shrink` remarks, the Design regions, the readme) now match the code. Two new tests cover M7 and one covers M8. The record lists grow 12/12 and shrink-drop 12/12, plus build and audit.

## Verification (by hand trace, no commands run)

- M7 test, width 67: overhead 7, container 60. Name has basis 2, min 30, shrink 0. Desc has basis 100, min 2, shrink 1. Only Desc shrinks, so the widths are 30 and 30. In `PlaceRemainderLeft`, Name's split width is 30, which is not below its minimum of 30, so the split is kept. Matches the test.
- Even split, width 80: container 73. Both columns have basis 2 and B has min 30. The flex pass gives 36.5 each, and the remainder goes left, so 37 and 36. Both are at or above their minimums. Matches.
- Yield case (not tested; traced): B has natural 50 and the same width 80. Flex freezes B at 50 and A gets 23. The split would put B at 36, which is under 50, so `PlaceRemainderLeft` returns and the widths stay 23 and 50. Correct.
- M8 test: width 50 gives 23/20 (HoldFloors), width 28 gives 1/20 (HoldFloors), width 27 gives 1/19 (DropFloors, with Id fixed at 1 and Desc basis 20), and width 9 gives 1/1. Going from Fit to HoldFloors (around width 57/56) and from HoldFloors to DropFloors, each column's width stays the same or drops by one cell. The monotonic assertion holds.
- DropFloors runs only after HoldFloors overflows. HoldFloors overflows only when the floors plus one cell per no-shrink column exceed the container, which is the same as the DropFloors basis sum. So DropFloors always shrinks and never has spare cells to give out.

## Issues

None.
