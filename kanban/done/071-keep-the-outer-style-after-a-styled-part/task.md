# Keep the outer style after a styled part

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [x] **RR-ansi-text-02:** Styling text that already contains a styled part loses the outer style.

## What to do

Keep the outer style after a styled part. `WithStyle` applies its style again after each inner reset, including the short form `\e[m`.

## Findings

### RR-ansi-text-02

- **Where:** `ansi-color-extensions.cs:29` (`WithStyle`), used by all the other methods
- **Fix:** in `WithStyle`, reapply `colorCode` after each reset that is not at the end of the text.
  Recognize `\e[m` as well as `\e[0m`. The line writers can then call the same helper.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T5 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
