# Never report a window size of 0

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-core-io-02:** WindowWidth can be 0 where the contract promises 80.

## What to do

Never report a window size of 0. Apply the 80 and 24 fallback once in `TimeWarpTerminal`, through a small helper with its own test. Delete the guard in `WriteTable`, and replace the `TestTerminal` test of that guard. Correct the remarks in `iterminal.cs`.

## Findings

### RR-core-io-02


## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T3 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

## Resume note

2026-12-26

```text
If the pull request has merge conflicts with master: other tasks of the same set merged first. Merge origin/master into this branch, resolve the conflicts so that both sides keep their intent, run the build and the tests, and commit. Do not rebase. If it stopped for another reason, read the reason in work.md and continue from there.
```
