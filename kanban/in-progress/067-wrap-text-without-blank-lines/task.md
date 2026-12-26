# Wrap text without blank lines

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-ansi-text-01:** A word that exactly fills the line is followed by a blank line.
- [ ] **RR-ansi-text-06:** Wrapping breaks at a non-breaking space (constructed trigger).
- [ ] **RR-x-02:** No test checks the basic rendering rules over a range of widths.

## What to do

Wrap text without blank lines. Test whether a word fits without its trailing space, and drop a space that would overflow. Never break at a non-breaking space. Start the test file that checks rendering over a range of widths, with the rule "wrapping never adds a blank line".

## Findings

### RR-ansi-text-01

- **Where:** `widgets/ansi-string-utils.wrap.cs:62-99` (`WrapText`), `:356-381` (`BreakLongWord`)
- **Fix:** test whether a word fits by its width without the trailing whitespace. When that
  whitespace would overflow the line, drop it. Current expectations such as `"Hello "` at width 10
  still hold.

### RR-ansi-text-06

- **Where:** `widgets/ansi-string-utils.wrap.cs:265` (`char.IsWhiteSpace`), `:392,406` (`TrimStart`)
- **Fix:** one `IsBreakSpace(char)` helper that excludes those three characters, used by the
  tokenizer and by both trims.

### RR-x-02

- **Where:** `tests/table-widget-08-shrink-drop.cs:277`; `tests/table-widget-10-column-roles.cs:175,209,242`;
  `tests/table-widget-11-word-wrap.cs:183`
- **Fix:** one test file that builds tables, panels, and layouts from a fixed random seed and checks these
  rules at every width in a range. Add each rule together with the fix it covers, so the suite stays green.
  It also settles whether `TrimToContainer` is ever needed (RR-widgets-08), and it can look for the cause of
  the 70 over-wide layouts that RR-layout-02 left open.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T1 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
