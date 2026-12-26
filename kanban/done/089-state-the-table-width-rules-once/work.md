## Session

- Implementation: 01a2b47c-bdb7-7a40-b5e4-57eeaa7ba2f3 (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T22:37:53Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session e42e403b-1dce-487b-b6b5-8c462a2d32c1, max-turns 120, artifacts verdict.json — 2026-12-26T22:39:34Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T22:41:21Z

## Goal (implementer restatement)

- State the table width rules once.
- RR-docs-samples-02: Documentation drift: the skill describes the table as it was before 2.0.0-beta.5.
- The XML comments hold the exact rules, the readme keeps the role table and one example, and the skill points there.
- Replace the section with the column-role table and one example, and refer to the readme for the rest.
- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
## Notes

Task 081 already introduced roles in the skill. Its builder list still omits the presets, and the properties, examples and width guidance repeat parts of the readme. The XML comments leave out the final shrink order and how text columns split leftover cells.

## Results

The terminal skill lists the table builder methods for rows, borders and headers and points to the README’s column-role table and single example. The packaged README uses absolute GitHub links to the source. The XML comments on Table and TableColumn explain natural sizing, optional columns, spare cells and the order in which columns shrink. Rendering behavior is unchanged.

### Review disposition

- Round 1, effort 2, roster `general`, reviewed at e18957d02b2d0f3a58dc4e8e5ee877052f0bc2be.
- Two open suggestions (M1 readme links in the package, M2 table builder methods dropped from the skill). No bugs or nits. The fix pass addressed both.
- Round 2, effort 1, roster `general`, reviewed at d017e20b44b54a801c7c8e093ae124abbb6bfd5e. M1 and M2 are fixed. No new findings.
- Final counts: 2 suggestions fixed, 0 open, 0 wontfix. Disposition: `clean`.
- Files: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`.

### How to validate

- Smoke — Follow the skill’s TableBuilder link to the README and open the three XML source links. Compare the example and wrapping defaults with TableBuilder.
- Expect — One role table and one example cover all four presets. The linked comments explain how fitted and redirected tables differ. Checked the local targets, example count and defaults.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/layout-05-nesting.cs` passed (3 tests).
- `dotnet run --file tests/layout-10-widgets.cs` passed (1 tests).
- `dotnet run --file tests/rendering-01-width-range.cs` passed (8 tests).
- `dotnet run --file tests/table-widget-01-basic.cs` passed (10 tests).
- `dotnet run --file tests/table-widget-02-borders.cs` passed (6 tests).
- `dotnet run --file tests/table-widget-03-styling.cs` passed (11 tests).
- `dotnet run --file tests/table-widget-04-column-widths.cs` passed (7 tests).
- `dotnet run --file tests/table-widget-05-shrink.cs` passed (16 tests).
- `dotnet run --file tests/table-widget-06-emoji.cs` passed (3 tests).
- `dotnet run --file tests/table-widget-07-grow.cs` passed (11 tests).
- `dotnet run --file tests/table-widget-08-shrink-drop.cs` passed (12 tests).
- `dotnet run --file tests/table-widget-09-natural-width.cs` passed (6 tests).
- `dotnet run --file tests/table-widget-10-column-roles.cs` passed (10 tests).
- `dotnet run --file tests/table-widget-11-word-wrap.cs` passed (9 tests).
- `dotnet run --file tests/table-widget-12-max-lines.cs` passed (8 tests).
- `dotnet run --file tests/terminal-static-05-widgets.cs` passed (16 tests).
- `ganda repo audit --fix` passed 47 checks with zero failures. The existing `[_Imports.cs]` pattern in `.editorconfig` line 11 triggered one advisory about unmatched paths.

#### Round 1 fixes

- Smoke — Inspect `readme.md` inside the built NuGet package and compare the skill’s method list with `table-builder.cs`.
- Expect — All three absolute GitHub links resolve to source paths on `origin/master` (M1). All seven methods appear alongside the existing preset guide link (M2). Both checks passed.
- `./bin/dev build` passed with zero warnings and errors. This pass changed only Markdown and neither finding named a test file.
- `ganda repo audit --fix` passed 47 checks with zero failures and the existing `[_Imports.cs]` advisory at `.editorconfig:11`.
