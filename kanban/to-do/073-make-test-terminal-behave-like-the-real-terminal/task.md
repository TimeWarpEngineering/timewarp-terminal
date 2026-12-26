# Make `TestTerminal` behave like the real terminal

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-core-io-03:** TestTerminal.ReadLine skips queued keys (constructed trigger).
- [ ] **RR-core-io-04:** Color getters return -1 on Unix, not gray and black.
- [ ] **RR-core-io-14:** Dead code in TestTerminal.

## What to do

Make `TestTerminal` behave like the real terminal. `ReadLine` takes queued keys first. The color getters document -1 as "unknown", and `TestTerminal` starts and resets to it. Delete the dead code.

## Findings

### RR-core-io-03


### RR-core-io-04


### RR-core-io-14


## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T7 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
