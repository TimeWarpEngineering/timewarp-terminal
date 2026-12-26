# Correct Layout sizes

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 067
- 098

## Decisions

- Layout moves into the main package, and the separate package ends.

## Checklist

- [x] **RR-layout-01:** Content collapses to one cell wide in a nested or unstretched column (constructed trigger).
- [x] **RR-layout-02:** A narrow terminal makes an end-aligned or reversed row throw (constructed trigger).
- [x] **RR-x-02:** No test checks the basic rendering rules over a range of widths.

## What to do

Correct Layout sizes. Containers get a natural width, so nested columns keep their text readable. A row that does not fit is placed from the left instead of throwing. Give nested width its own test, and add "`Render` never throws" to the task 067 test file.

## Findings

### RR-layout-01

- **Where:** `layout-engine.cs:222-260` (`ApplyItemFlex`), called at `:135` and `:141`
- **Fix:** give containers a natural width, computed bottom-up: the sum of the children plus gaps for a
  row, the widest child for a column. In a row parent, use it as the basis, as leaves do today. In a
  column parent that does not stretch, set it as the width, with a maximum of 100%. This needs no Yoga
  measure function, so the rounding rule in the engine's Design region is unaffected.

### RR-layout-02

- **Where:** `layout-canvas.cs:63-74`
- **Fix:** decide one overflow rule and record it in Design. The simplest: when a row does not fit, place
  it from the left, as `FlexStart` does. Clipping at the container width is the alternative and also
  answers the next point. Keep the exception for real overlaps.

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

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T33 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

## Resume note

2026-12-26

```text
If the pull request has merge conflicts with master: other tasks of the same set merged first. Merge origin/master into this branch, resolve the conflicts so that both sides keep their intent, run the build and the tests, and commit. Do not rebase. If it stopped for another reason, read the reason in work.md and continue from there.
```
