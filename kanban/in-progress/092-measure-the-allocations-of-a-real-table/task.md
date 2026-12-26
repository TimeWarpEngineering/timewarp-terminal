# Measure the allocations of a real table

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 076

## Checklist

- [ ] **RR-ansi-text-11:** Measuring width allocates a string for every character.

## What to do

Measure the allocations of a real table. Walk the text as a span only if the measurement shows they matter. Otherwise close the task.

## Findings

### RR-ansi-text-11

- **Where:** `widgets/unicode-width.cs:349-361`; the same enumerator is used in
  `widgets/ansi-string-utils.cs:247,301,350` and `widgets/ansi-string-utils.wrap.cs:356`
- **Fix:** walk a `ReadOnlySpan<char>` with `StringInfo.GetNextTextElementLength`. Handle runs of
  printable ASCII before calling it.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T28 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
