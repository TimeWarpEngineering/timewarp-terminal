## Session

- Implementation under ganda task work 076, 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:42:52Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 53808c50-04e9-4b6f-9122-a61cf859cdf0, max-turns 120, artifacts verdict.json — 2026-12-26T18:45:00Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T18:47:42Z

## Goal (implementer restatement)

Measure text as the Design regions say.

- RR-ansi-text-03: Generate the width table from the Unicode data files. Replace the range checks with a sorted table generated from EastAsianWidth.txt and emoji-data.txt, and a binary search.
- RR-ansi-text-04: Expand tabs to spaces in SplitLines and record the tab width.
- RR-ansi-text-05: Narrow the Design sentence on escape sequences to the forms the code handles.
- Check that each place still looks as described before changing it.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
## Notes

Confirmed the hand-written ranges, zero-width control handling, missing tab expansion and overbroad ANSI Design claim in the claimed tree.

## Results

UnicodeWidth now binary-searches 122 intervals generated from Unicode 16 EastAsianWidth and Emoji_Presentation data. Zero-width rules still take precedence. SplitLines expands each tab to four spaces so widget borders align independently of terminal tab stops. The ANSI documentation lists the CSI, OSC and two-byte ESC forms the regex recognizes. Other escape forms can still contribute to measured width.

### Review disposition

- Round 1 (effort 2, roster general) reviewed 9045a2940de9293c635397230f416359217f9529: no bugs. The reviewer requested fixes for M1 and M2. M3 and M4 (nits) are wontfix.
- Fix pass 2 addressed M1 by documenting supported escape sequences and four spaces per tab in the styling guide and correcting the StripAnsiCodes return description. For M2, all 98 tests across the 11 named files passed, including emoji width and wrapping in tables, layouts and panels.
- Round 2 (effort 1, roster general) reviewed 9c83b53bbb82669a8647b73170a490f5e4dcb5e0: M1 and M2 are fixed, with no new findings.
- Final counts: 0 open, 2 fixed (1 suggestion, 1 nit), 2 wontfix (2 nits).
- Disposition: accepted-exceptions. M3: a tab in a table header, panel header or rule title still counts as zero cells; the trigger is constructed and the card scopes the fix to SplitLines. M4: the width-table generator is a short Python maintenance script that build, tests and CI do not use.
- Records: `review/review-framework.md`, `review/round-1/` and `review/round-2/`.

### How to validate

- Smoke with `python3 tools/generate-unicode-width.py` and the test commands below. Expect an unchanged table, one cell for U+1F6E0 alone and two with VS16, four spaces per tab across styled lines, and equal panel border and content widths.
- An independent set comparison against both Unicode files matched all 182,745 code points in the generated intervals before zero-width overrides.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/ansi-string-utils-02-wrap-text.cs` passed 17 tests.
- `dotnet run --file tests/ansi-string-utils-03-emoji-width.cs` passed 7 tests.
- `dotnet run --file tests/ansi-string-utils-04-split-lines.cs` passed 7 tests.
- `dotnet run --file tests/layout-04-wrap.cs` passed 1 test.
- `dotnet run --file tests/layout-06-emoji-ansi.cs` passed 1 test.
- `dotnet run --file tests/layout-10-widgets.cs` passed 1 test.
- `dotnet run --file tests/panel-widget-01-basic.cs` passed 20 tests.
- `dotnet run --file tests/panel-widget-03-word-wrap.cs` passed 10 tests.
- `dotnet run --file tests/table-widget-06-emoji.cs` passed 3 tests.
- `dotnet run --file tests/table-widget-11-word-wrap.cs` passed 9 tests.
- `dotnet run --file tests/unicode-width-01-basic.cs` passed 22 tests.
- `ganda repo audit --fix` passed 47 checks with zero failures. The written-paths advisory concerns the existing Spectre.Console comparison and .editorconfig, both outside this change.
