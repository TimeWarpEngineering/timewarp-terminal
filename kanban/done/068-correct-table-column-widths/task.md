# Correct table column widths

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 067

## Checklist

- [x] **RR-widgets-01:** Capped Grow column hands spare cells to columns that must not grow.
- [x] **RR-widgets-02:** Hidden headers still set the column widths.
- [x] **RR-widgets-05:** Empty column is not drawn but still costs three cells (constructed trigger).
- [x] **RR-widgets-08:** Two of the width-solver steps do nothing.
- [x] **RR-x-02:** No test checks the basic rendering rules over a range of widths.

## What to do

Correct table column widths. Give spare cells only to columns that grow. Ignore hidden headers. Use one list of visible columns for measuring and drawing. Delete the second `RunFlexPass` and its `pinned` argument. Add the column and natural-width rules to the task 067 test file. Delete `TrimToContainer` only if that test shows it is never entered.

## Findings

### RR-widgets-01

- **Where:** `table-widget.widths.cells.cs:30-53` (`AddSpareCells`), called at
  `table-widget.widths.cs:248-251`
- **Fix:** delete `AddSpareCells` and its call. By reading, the call is reached only when no Grow
  column can take more: while one can, the Flexbox row already fills the container and its edge
  rounding keeps the sum exact. The table is then narrower than the window, as `Expand` already
  behaves when all its columns are capped (`tests/table-widget-04-expand.cs`,
  `Should_stop_expanding_when_all_columns_are_capped`).

### RR-widgets-02

- **Where:** `table-widget.widths.cs:100` (`MeasureNaturalWidths`); `ShowHeaders` is read only
  in `table-widget.layout.cs:41,75`
- **Fix:** start from 0 when `ShowHeaders` is false. Fix RR-widgets-05 in the same change, because
  this makes zero-width columns easy to reach.

### RR-widgets-05

- **Where:** `table-widget.widths.cs:90,123-153,181-193` count every column;
  `table-widget.layout.cs:112,155,189,212` skip those with width 0
- **Fix:** exclude zero-width columns in `SelectVisibleColumns` and in `MeasureNaturalWidth`, so the
  solver and the renderer share one list of visible columns. The renderer's four `== 0` checks and
  its `hasNextNonZero` scan can then go.

### RR-widgets-08

- **Where:** `table-widget.widths.cs:237-245` (second `RunFlexPass`); `:63-67` with
  `table-widget.widths.cells.cs:122-151` (`TrimToContainer`)
- **Fix:** delete both, and `AddSpareCells` with RR-widgets-01. Settle the `TrimToContainer` claim
  first with a sweep over widths and column flags that asserts it is never entered.

### RR-x-02

- **Where:** `tests/table-widget-08-shrink-drop.cs:277`; `tests/table-widget-10-column-roles.cs:175,209,242`;
  `tests/table-widget-11-word-wrap.cs:183`
- **Fix:** one test file that builds tables, panels, and layouts from a fixed random seed and checks these
  rules at every width in a range. Add each rule together with the fix it covers, so the suite stays green.
  It also settles whether `TrimToContainer` is ever needed (RR-widgets-08), and it can look for the cause of
  the 70 over-wide layouts that RR-layout-02 left open.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T2 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

## Resume note

2026-12-26

```text
If the pull request has merge conflicts with master: other tasks of the same set merged first. Merge origin/master into this branch, resolve the conflicts so that both sides keep their intent, run the build and the tests, and commit. Do not rebase. If it stopped for another reason, read the reason in work.md and continue from there.
```
