# Run the tests in one program

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 093

## Decisions

- The static `Terminal.CancelKeyPress` is deleted.

## Checklist

- [x] **RR-delivery-05:** Tests take 69% of the CI pipeline because each file starts its own process.

## What to do

Run the tests in one program. Time one combined run first. That process startup is the main cost is a hypothesis.

## Findings

### RR-delivery-05

- **Where:** `endpoints/test.cs:127-164`
- **Fix:** compile the test files into one program. They already contain the `#if !JARIBU_MULTI` switch for
  this, but nothing here sets it. timewarp-amuru has a working runner in
  `tests/timewarp-amuru/multi-file-runners/`.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T32 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
