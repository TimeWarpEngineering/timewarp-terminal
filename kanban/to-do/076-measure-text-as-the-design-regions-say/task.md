# Measure text as the Design regions say

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-ansi-text-03:** Width table does not match the Unicode 16 rule it states (constructed trigger).
- [ ] **RR-ansi-text-04:** A tab counts as zero cells (constructed trigger).
- [ ] **RR-ansi-text-05:** Some escape sequences are counted as visible text (constructed trigger).

## What to do

Measure text as the Design regions say. Generate the width table from the Unicode data files. Expand tabs in `SplitLines` and record the tab width. Narrow the Design sentence on escape sequences to the forms the code handles.

## Findings

### RR-ansi-text-03

- **Where:** `widgets/unicode-width.cs:10-18` (the rule), `:82-332` (the ranges)
- **Fix:** replace the 250 lines of range checks with a sorted table generated from
  `EastAsianWidth.txt` and `emoji-data.txt`, and a binary search. The commit that last corrected the
  ranges by hand (`e085b25799`, task 022) fixed the same kind of error.

### RR-ansi-text-04

- **Where:** `widgets/unicode-width.cs:45-49,357-361`
- **Fix:** expand tabs to spaces in `SplitLines`, which table cells, panels, and layout text already
  pass through. Its Design region already makes it the one place that normalizes line breaks. The
  tab width is a new choice to record there.

### RR-ansi-text-05

- **Where:** `widgets/ansi-string-utils.cs:10-14,49`
- **Fix:** extend the regex with `ESC`, intermediate bytes `0x20-0x2F`, and a final byte
  `0x30-0x7E`, and with string sequences (`ESC P`, `X`, `^`, `_`) up to their terminator. Otherwise
  narrow the Design claim to CSI, OSC, and the listed two-byte sequences.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T11 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
