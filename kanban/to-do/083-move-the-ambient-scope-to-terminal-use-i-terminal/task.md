# Move the ambient scope to `Terminal.Use(ITerminal)`

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-core-io-08:** Move the ambient scope from the test double to Terminal (includes an evidence gap).

## What to do

Move the ambient scope to `Terminal.Use(ITerminal)`. Delete both `Resolve` overloads. Reduce `TestTerminalContext` to that call, or delete it. Write "production types do not name test types" into the Design region of `terminal-static.cs`, with a test.

## Findings

### RR-core-io-08


## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T18 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
