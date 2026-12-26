## Session

- Implementation under ganda task work, task 092 (2026-12-27).
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T20:09:15Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session f4c34487-026e-4011-856c-340b189548e8, max-turns 120, artifacts verdict.json — 2026-12-26T20:10:35Z

## Goal (implementer restatement)

- Measure the allocations of a real table.
- RR-ansi-text-11: Measuring width allocates a string for every character.
- Walk the text as a span only if the measurement shows they matter. Otherwise close the task.
- Check that each place still looks as described before changing it.
- Walk a `ReadOnlySpan<char>` with `StringInfo.GetNextTextElementLength` in unicode-width.cs, ansi-string-utils.cs and ansi-string-utils.wrap.cs.
- Handle runs of printable ASCII before calling it.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Done

## Notes

Confirmed all five enumerators before editing at unicode-width.cs line 230, ansi-string-utils.cs lines 291, 353 and 387, and ansi-string-utils.wrap.cs line 322. Width measurement materialized each cluster and the ANSI loops measured it again. The ASCII scan leaves the last base before a non-ASCII character for grapheme segmentation so marks and keycaps stay attached.

## Results

The existing three-row weather table allocated about 39,769 bytes per render. Switching width measurement, truncation and wrapping to span slices and counting printable ASCII runs reduced that to 32,184 bytes, saving about 7,584 bytes (19.1%) per render. All seven output lines matched byte for byte.

### Review disposition

- Round 1, effort 2, roster `general`, reviewed at a02a68c. Findings: 0 bug, 0 suggestion, 0 nit.
- Disposition: `clean`. No `wontfix` and no escalation.
- Files: `review/review-framework.md` and `review/round-1/merged.md` (written by the host).

### How to validate

- Smoke — Use the first weather table in `tests/table-widget-06-emoji.cs` in a temporary Release runfile. Build the table once, warm up with 100 calls to `table.Render(80)`, then take the difference of `GC.GetAllocatedBytesForCurrentThread()` around 1,000 synchronous renders, three times. Print the counts outside the measured loop and print one render for comparison. Run with `DOTNET_TieredCompilation=0 dotnet run --file tests/measure092.cs -c Release` on both revisions (.NET SDK 11.0.101).
- Expect — Identical aligned rows and lower allocations. Before batches used 39,768,520 / 39,768,416 / 39,768,520 bytes. After batches used 32,184,416 / 32,184,416 / 32,184,312 bytes. These are observations for this table, not a fixed threshold.
- Smoke — Run the commands below. Expect intact combining sequences and keycaps at wrap and truncation boundaries, and equal display widths across table rows.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/unicode-width-01-basic.cs` passed 23/23.
- `dotnet run --file tests/ansi-string-utils-03-emoji-width.cs` passed 8/8 after correcting the test constant name (IDE1006).
- `dotnet run --file tests/table-widget-06-emoji.cs` passed 3/3.
- `dotnet run --file tests/ansi-string-utils-02-wrap-text.cs` passed 17/17.
- `dotnet run --file tests/ansi-string-utils-01-basic.cs` passed 23/23.
- `ganda repo audit --fix` passed 47 checks with zero failures. The existing `written-paths` advisory for `[_Imports.cs]` in .editorconfig line 11 is outside the card.
