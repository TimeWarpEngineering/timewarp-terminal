# Make `Panel` and `Rule` immutable records

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 075
- 080
- 081

## Checklist

- [x] **RR-widgets-12:** Make widget models immutable and delete the hand-written copies.

## What to do

Make `Panel` and `Rule` immutable records. and delete the hand-written copies. `Table` can follow, with rows copied in `AddRow`.

## Findings

### RR-widgets-12

- **Where:** `panel-widget.cs:370-383`; `rule-widget.cs:166-175`; `table-builder.cs:326-350`
- **Fix:** make `Panel` and `Rule` immutable records with `init` properties. A builder step becomes
  `Panel = Panel with { … }`, and `Build()` returns the current value, so the copies go. `Table`
  can follow with an immutable `TableColumn` and rows copied in `AddRow`. The snapshot tests assert
  that two builds are different objects, which still holds when a setter ran between them.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T17 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
