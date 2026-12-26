# Delete `TimeWarpConsole` and `TestConsole`

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-core-io-05:** Delete TimeWarpConsole and TestConsole, which have no consumer.
- [ ] **RR-core-io-09:** ITerminal supplies the IConsole write bridges.
- [ ] **RR-core-io-15:** Documentation drift: AGENTS.md names the wrong files.

## What to do

Delete `TimeWarpConsole` and `TestConsole`. Move `GetErrorLines` to `TestTerminal`. Implement the three `IConsole` write bridges once in `ITerminal`. Nobody has compiled that form; if it fails, use one shared helper. Delete `AGENTS.md` in the same folder.

## Findings

### RR-core-io-05


### RR-core-io-09


### RR-core-io-15


## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T12 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
