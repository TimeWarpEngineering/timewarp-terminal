# State the table width rules once

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 081

## Checklist

- [x] **RR-docs-samples-02:** Documentation drift: the skill describes the table as it was before 2.0.0-beta.5.

## What to do

State the table width rules once. The XML comments hold the exact rules, the readme keeps the role table and one example, and the skill points there.

## Findings

### RR-docs-samples-02

- **Where:** `skills/terminal/SKILL.md:261` (builder methods), `:286-296` (column properties),
  `:366-370` (behavior)
- **Fix:** replace the section with the column-role table and one example, and refer to the readme for
  the rest. `SKILL.md:15` already tells the reader to fetch the readme.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T24 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
