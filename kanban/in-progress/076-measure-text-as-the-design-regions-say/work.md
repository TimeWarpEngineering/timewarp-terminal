## Session

- Implementation under ganda task work 076, 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:42:52Z

## Goal (implementer restatement)

Measure text as the Design regions say.

- RR-ansi-text-03: Generate the width table from the Unicode data files. Replace the range checks with a sorted table generated from EastAsianWidth.txt and emoji-data.txt, and a binary search.
- RR-ansi-text-04: Expand tabs to spaces in SplitLines and record the tab width.
- RR-ansi-text-05: Narrow the Design sentence on escape sequences to the forms the code handles.
- Check that each place still looks as described before changing it.
- Change only what this card names. Stop before a release.

## Notes

Confirmed the hand-written ranges, zero-width control handling, missing tab expansion and overbroad ANSI Design claim in the claimed tree.

## Results

UnicodeWidth now binary-searches 122 intervals generated from Unicode 16 EastAsianWidth and Emoji_Presentation data. Zero-width rules still take precedence. SplitLines expands each tab to four spaces so widget borders align independently of terminal tab stops. The ANSI documentation lists the CSI, OSC and two-byte ESC forms the regex recognizes. Other escape forms can still contribute to measured width.

### How to validate

- Smoke with `python3 tools/generate-unicode-width.py` and the test commands below. Expect an unchanged table, one cell for U+1F6E0 alone and two with VS16, four spaces per tab across styled lines, and equal panel border and content widths.
- An independent set comparison against both Unicode files matched all 182,745 code points in the generated intervals before zero-width overrides.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/unicode-width-01-basic.cs` passed 22 tests.
- `dotnet run --file tests/ansi-string-utils-04-split-lines.cs` passed 7 tests.
- `dotnet run --file tests/panel-widget-01-basic.cs` passed 20 tests.
- `ganda repo audit --fix` passed 47 checks with zero failures. The written-paths advisory concerns the existing Spectre.Console comparison and .editorconfig, both outside this change.
