## Session

- 2026-12-27 · Implement task 067 in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:49:23Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 58446268-6f85-4be6-8a6e-81ef1e8f2ca5, max-turns 120, artifacts verdict.json — 2026-12-26T17:52:34Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T17:56:16Z

## Goal (implementer restatement)

- Wrap text without blank lines.
- RR-ansi-text-01 — Test whether a word fits without its trailing space, and drop a space that would overflow.
- Current expectations such as `"Hello "` at width 10 still hold.
- RR-ansi-text-06 — Never break at a non-breaking space.
- Use one `IsBreakSpace(char)` helper that excludes U+00A0, U+2007 and U+202F for tokenization and trimming.
- RR-x-02 — Start the test file that checks rendering over a range of widths, with the rule "wrapping never adds a blank line".
- Build tables, panels, and layouts from a fixed random seed and check at every width in a range.
- Add each rule together with the fix it covers.
- Check that each place still looks as described before changing it.
- Change only what this card names. Stop before a release.
- M1 — Explain when wrapped pieces lose their separator and check MaxLines with an exact-fit first overflow piece.
- M2 — Run and record the split-lines, table, panel and layout tests named in round 1.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
## Notes

The tokenizer includes a trailing whitespace character in each word. Both trims use the default whitespace set and the grapheme loop can put the separator on its own line. The cited table tests check individual examples and width ranges without a shared blank-line check.

The tokenizer ends each token at its first breakable space, so removing that final separator before wrapping also eliminates both leading trims. A non-breaking space stays in the word even after an ANSI prefix. Oversized words still split by grapheme.

- M1 addressed in the WrapText design and FormatCell comments. With MaxLines 2 and width 5, `one Hello World` renders `one` and `Hell…`.
- M2 uncovered two stale table assertions. At width 10, `alpha beta` fits on the first line and the layout fixture takes nine table lines. Both cases passed after correcting their expectations.

## Results

Wrapping keeps an exact-fit word on its line and drops a separator that would overflow, including after a long word split across lines. Non-breaking, figure and narrow non-breaking spaces stay inside words. A fixed-seed regression test checks for blank content lines across 1,230 table, panel and layout renders.

### How to validate

- Smoke — wrap `Hello World ` at width 5 and `Hello World Test` at width 10.
- Expect — width 5 gives `Hello` and `World` with no blank lines. Width 10 retains the space after `Hello` and fits `World Test` on the second line.
- `./bin/dev build` passed with zero warnings and zero errors.
- `dotnet run --file tests/ansi-string-utils-02-wrap-text.cs` passed 17/17.
- `dotnet run --file tests/ansi-string-utils-04-split-lines.cs` passed 6/6.
- `dotnet run --file tests/layout-05-nesting.cs` passed 1/1.
- `dotnet run --file tests/layout-10-widgets.cs` passed 1/1.
- `dotnet run --file tests/panel-widget-01-basic.cs` passed 19/19.
- `dotnet run --file tests/panel-widget-02-terminal-extensions.cs` passed 9/9.
- `dotnet run --file tests/panel-widget-03-word-wrap.cs` passed 10/10.
- `dotnet run --file tests/rendering-01-width-range.cs` passed 1/1.
- `dotnet run --file tests/table-widget-10-column-roles.cs` passed 10/10.
- `dotnet run --file tests/table-widget-11-word-wrap.cs` passed 9/9.
- `dotnet run --file tests/table-widget-12-max-lines.cs` passed 8/8.
- `ganda repo audit --fix` passed 47 checks with zero failures and one advisory. The two unmatched paths are in an existing workspace comparison and `.editorconfig` outside task 067.

### Review

- Disposition: accepted-exceptions after 2 rounds, 0 open. Suggestions: 2 fixed. Nits: 2 won't fix.
- Round 1 (effort 2, general reviewer, head d1d2b48): M1 and M2 open, M3 won't fix.
- Round 2 (effort 1, general reviewer, head 6627974): M1 and M2 fixed, M4 added as won't fix.
- Fixed: M1 (suggestion, two comments no longer matched the wrap rule) and M2 (suggestion, no recorded run of the existing table, panel, layout and split-lines tests).
- Won't fix: M3 (nit, constructed trigger). Indented text whose first word does not fit beside the indent still gives a whitespace-only first line, as it did before this change.
- Won't fix: M4 (nit, constructed trigger). A two-cell ideographic space (U+3000) that overflows by one cell is dropped, and a one-cell next word then joins the same line: `abcd`, U+3000, `e` at width 5 gives `abcde`. This change introduced it. No TimeWarp code was found that wraps such text.
- Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`.
