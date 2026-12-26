## Goal (implementer restatement)

- Delete second names in the widget API.
- RR-widgets-13 — Delete widget API that has no consumer.
- Delete the three aliases `ToTable()`, `ToPanel()`, and `ToRule()`.
- Delete `Expand` and `HeaderColor`.
- Make `LineChars` internal.
- Keep `ShowRowSeparators`, the color arguments, and `TruncateMode.Middle`.
- RR-widgets-14 — One glyph record instead of eleven switches.
- Replace `BoxChars` with one internal `BorderGlyphs` record with a value per style and a single switch without a catch-all arm.
- Have `RenderWithBorder` read one value instead of making eleven calls.
- Check that each place still looks as described before changing it.
- Change only what this card names. Stop before a release.

## Session

- 2026-12-27 — Implemented in the task 080 claim.
- Checked the current builders, width calculation, header formatter, and glyph lookups against the findings. All three aliases still delegated to Build. Both panels and tables used BoxChars.
- Migrated the width tests and sample to column Grow. Styled headers now carry ANSI color in the header text. The public API removals break callers that used those members.
- Each named border style retains its original eleven glyphs. An undefined BorderStyle value now throws ArgumentOutOfRangeException instead of producing spaces.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T19:04:32Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 10918e19-a801-4545-bf84-5e796a301bff, max-turns 120, artifacts verdict.json — 2026-12-26T19:06:35Z
- Fix pass 2 addressed M1 by running all 17 named test files sequentially and verifying the samples. The CLI has no test files parameter. CI runs the full suite.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T19:11:51Z

## Results

Removed the three builder aliases, table-wide expansion, and the separate column header color setting. Callers can use Build(), opt individual columns into Grow, and style header text directly. Panels and tables now select one internal BorderGlyphs value per render. LineChars is internal. Row separators, color arguments, and middle truncation remain available.

### How to validate

- Smoke — Run the following widget tests in sequence. Render bordered tables with row separators and a styled header, then compare fitted and natural widths.
- Expect — Each border style keeps its corners and junctions, header styling resets, and only growing columns take spare width. Redirected output stays at content width. Narrow tables shrink, drop columns and wrap according to column settings. Nested layouts respect minimum widths.
- `./bin/dev build` passed with zero warnings and zero errors.
- `dotnet run --file tests/table-widget-03-styling.cs` passed all 11 tests.
- `dotnet run --file tests/table-widget-04-column-widths.cs` passed all 7 tests.
- `dotnet run --file tests/table-widget-09-natural-width.cs` passed all 6 tests.
- `dotnet run --file tests/table-widget-02-borders.cs` passed all 6 tests.
- `dotnet run --file tests/table-widget-01-basic.cs` passed all 10 tests.
- `dotnet run --file tests/panel-widget-01-basic.cs` passed all 23 tests.
- `dotnet run --file tests/rule-widget-01-basic.cs` passed all 11 tests.
- `dotnet run --file tests/layout-01-basic.cs` passed 1 test.
- `dotnet run --file tests/layout-02-row-column.cs` passed 2 tests.
- `dotnet run --file tests/layout-03-grow.cs` passed 1 test.
- `dotnet run --file tests/layout-04-wrap.cs` passed 1 test.
- `dotnet run --file tests/layout-05-nesting.cs` passed 1 test.
- `dotnet run --file tests/layout-06-emoji-ansi.cs` passed 1 test.
- `dotnet run --file tests/layout-07-rounding.cs` passed 3 tests.
- `dotnet run --file tests/layout-08-min-width.cs` passed 1 test.
- `dotnet run --file tests/layout-09-terminal-extensions.cs` passed 4 tests.
- `dotnet run --file tests/layout-10-widgets.cs` passed 1 test.
- `dotnet run --file tests/rendering-01-width-range.cs` passed 1 test.
- `dotnet run --file tests/table-widget-05-shrink.cs` passed 16 tests.
- `dotnet run --file tests/table-widget-07-grow.cs` passed 12 tests.
- `dotnet run --file tests/table-widget-08-shrink-drop.cs` passed 12 tests.
- `dotnet run --file tests/table-widget-10-column-roles.cs` passed 10 tests.
- `dotnet run --file tests/table-widget-11-word-wrap.cs` passed 9 tests.
- `dotnet run --file tests/table-widget-12-max-lines.cs` passed 8 tests.
- `./bin/dev verify-samples` verified all six samples, including `samples/table-widget.cs`.
- `ganda repo audit --fix` passed 47 checks with no failures. The written-paths advisory flags two untouched files, the 2025 Spectre comparison and .editorconfig.

### Review disposition

- Disposition: clean. Two rounds, one general reviewer.
- Final counts: 0 open, 1 fixed (M1, suggestion), 0 wontfix.
- M1 asked for recorded runs of the width solver, layout and sample checks. Fix pass 2 recorded them. The product code did not change after round 1.
- Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`.

## Review

- Round 1: Blocked — open M1
- Round 2: Done
