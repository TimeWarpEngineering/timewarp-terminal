# Delete the static `CancelKeyPress` and finish the Ctrl+C tests

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 070

## Decisions

- The static `Terminal.CancelKeyPress` is deleted.

## Checklist

- [x] **RR-core-io-01:** CancelKeyPress runfile exits 0 on a failed check.

## What to do

Finish the Ctrl+C tests. Convert the static-event cases to Jaribu, or delete them with the event.

## Findings

### RR-core-io-01


## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T31 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
