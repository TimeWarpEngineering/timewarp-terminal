# Turn TWA0053 off for source/

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-core-io-10:** File-wide Design region switches off TWA0053.

## What to do

- The review of timewarp-source-generators decided this on 2026-12-26: a Design region that is wrapped around code does not allow the comments inside that code. This repository turns the rule off for `source/` in `.editorconfig`, where it is visible.
- Remove the file-wide Design region from the files that wrap their code in one. Keep the text that explains a design, at the top of the file.

## Findings

### RR-core-io-10


## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T26 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
