# Give each table column one role

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 068

## Checklist

- [x] **RR-widgets-11:** Replace Grow, Shrink, and DropPriority with one column role.
- [x] **RR-widgets-04:** AddKeyColumn minWidth has no effect (constructed trigger).

## What to do

Give each table column one role. (key, text, or content) instead of `Grow`, `Shrink`, and `DropPriority`. `ColumnDrop` becomes the only way to state drop order. `AddKeyColumn` loses `minWidth`. Keep `AddColumn(string)`, which Jaribu calls.

## Findings

### RR-widgets-11

- **Where:** `table-column.cs:140,158,178`; `table-builder.cs:87-209`; `column-drop.cs`
- **Fix:** a closed set of roles on `TableColumn` (key, text, content), and `ColumnDrop` as the only
  way to state drop order. `AssignSlot` becomes a switch over role and pass, and the
  `Grow` with `Shrink = false` case goes away. The four `Add…Column` methods then differ in one
  argument and their defaults.

### RR-widgets-04

- **Where:** `table-builder.cs:87-99`; `table-widget.widths.cs:277-284,306-310,326-327`
- **Fix:** remove `minWidth` from `AddKeyColumn`. If the floor is wanted, use
  `min(natural, MinWidth)` as the HoldFloors minimum instead. The one-cell stop is stated in the
  Design region (`:16-19`), so removing the parameter is the smaller change.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T16 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
