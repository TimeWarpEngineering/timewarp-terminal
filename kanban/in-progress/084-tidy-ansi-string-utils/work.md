## Goal (implementer restatement)

Tidy `AnsiStringUtils`.

- RR-ansi-text-07: Put the open style and link state in one private `AnsiState` class with `Apply(code)`, `AppendClose(builder)`, and `AppendOpen(builder)`. The ref parameters and repeated blocks go away.
- RR-ansi-text-09: Move `TruncateWithEllipsis` and `TruncateMiddle` from Table to AnsiStringUtils as one public method that takes a `TruncateMode`, Middle included.
- RR-ansi-text-12: Delete the 1.0 history sentences and keep the mapping rule. Split the two passes of `TakeVisibleFromEnd` into two methods so each can use a plain name instead of `other2…`.
- Check each place against the review snapshot before changing it. Change only what this card names. Stop before a release.
- M1: Show Start, Middle and End truncation with a plain ellipsis in both AnsiStringUtils references.
- M2: Point the Table design comment to the public method and explain AlignCell padding.

## Session

Task 084 implementer, 2026-12-27. Confirmed all three findings in the claimed source.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T19:24:38Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 3bf5d1cb-12eb-4895-a472-817cb49c7743, max-turns 120, artifacts verdict.json — 2026-12-26T19:26:04Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T19:27:59Z

## Results

Table now uses the public `AnsiStringUtils.TruncateWithEllipsis` method for Start, Middle and End truncation. Wrapping, line splitting and truncation share one private state object for SGR styles and OSC 8 links. The suffix calculation now separates measuring the discarded prefix from rendering the tail. Removed the 1.0 history while retaining the color mapping and hyperlink argument order.

The styling guide and terminal skill now show how to truncate a styled path (M1). Table’s design comment points to the shared method and explains how AlignCell pads a wide grapheme’s unused column (M2).

### How to validate

Smoke test a red OSC 8 link containing `abcdef` with a five-column limit and `TruncateMode.Middle`.
Expect `ab…ef` with both pairs of letters red and linked, and the ellipsis plain and unlinked.

- `./bin/dev build` passed with zero warnings and zero errors on implementation and fix pass.
- `dotnet run --file tests/ansi-string-utils-01-basic.cs` passed 23 tests.
- `dotnet run --file tests/ansi-string-utils-02-wrap-text.cs` passed 17 tests.
- `dotnet run --file tests/ansi-string-utils-03-emoji-width.cs` passed 7 tests.
- `dotnet run --file tests/ansi-string-utils-04-split-lines.cs` passed 7 tests.
- `dotnet run --file tests/table-widget-05-shrink.cs` passed 16 tests.
- `dotnet run --file tests/table-widget-12-max-lines.cs` passed all 8 tests on implementation and fix pass.
- `ganda repo audit --fix` passed 47 checks with no failures on implementation and fix pass. The written-paths advisory concerns an unchanged comparison document in `.agent/workspace` and `.editorconfig:11`, outside task 084.

### Review disposition

Clean after two rounds at effort 1, with one general reviewer. M1 (suggestion) and M2 (nit) are fixed; no findings are open or wontfix. The framework is `review/review-framework.md`, and the last merged review is `review/round-2/merged.md`.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
