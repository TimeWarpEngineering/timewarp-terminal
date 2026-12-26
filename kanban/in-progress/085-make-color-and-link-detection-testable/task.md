# Make color and link detection testable

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-core-io-12:** Capability detection is untestable and its terminal list is old.

## What to do

Make color and link detection testable. Move the rules to a function of the redirect flags and an environment lookup, with a table test. Add Ghostty only after checking that it renders OSC 8 links.

## Findings

### RR-core-io-12


## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T20 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
