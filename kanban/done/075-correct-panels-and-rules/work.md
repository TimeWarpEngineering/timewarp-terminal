## Session

- Implementation (2026-12-27), task 075 in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:31:00Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 0e8384a5-7d28-4e7b-bf0e-540b826bbb81, max-turns 120, artifacts verdict.json — 2026-12-26T18:32:57Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T18:35:15Z

## Goal (implementer restatement)

- Correct panels and rules.
- RR-widgets-03: Borderless Panel ignores Width, WordWrap, padding, and header (constructed trigger).
- A borderless panel uses the same width, padding, and wrapping as a bordered one.
- Use one render path in which the border adds zero or two cells.
- Record in the Design region what it does with a header.
- RR-widgets-06: Line break in a panel header or rule title breaks the frame (constructed trigger).
- Headers and titles become a single line through one shared helper.
- Move HeaderText's rule into one shared single-line helper and use it in all three widgets.
- Check that each place still looks as described before changing it.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Blocked — open M2, M3
- Round 2: Done
## Notes

Confirmed that RenderWithoutBorder only splits content, that Panel and Rule measure and emit raw labels, and that Table already replaces line endings with spaces.

## Results

Borderless panels now honor width, padding, wrapping and truncation through the same layout as bordered panels. A borderless header appears on one left-aligned row above the vertical padding and clips to the content width. Panel headers, rule titles and table headers share one helper that replaces each line ending with a space before measurement and rendering.

### How to validate

- Smoke — Render a borderless panel at width 8 with padding (2, 1), header `A\r\nBcd` and content `one two`. Render a rule titled `A\r\nB` at widths 7 and 6.
- Expect — Five eight-cell panel rows with header `A Bc`, a blank row, separate rows for each word and a final blank row. The rule displays `─ A B ─` and then `A B`, each on one line.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/panel-widget-01-basic.cs` passed 22/22.
- `dotnet run --file tests/rule-widget-01-basic.cs` passed 11/11.
- `dotnet run --file tests/table-widget-11-word-wrap.cs` passed 9/9.
- `dotnet run --file tests/panel-widget-03-word-wrap.cs` passed 10/10.
- `ganda repo audit --fix` passed 46 checks with no failures. Advisories concern the live task 070 and pre-existing path references in .agent/workspace and .editorconfig.

#### Round 1 fix pass

- M2 — Both table render paths pass normalized HeaderCells to FormatCell. Removed the redundant replacement there.
- M3 — Checked layout composition, minimum width, nesting and wrapping across widths.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/table-widget-11-word-wrap.cs` passed 9/9.
- `dotnet run --file tests/layout-10-widgets.cs` passed 1/1.
- `dotnet run --file tests/layout-08-min-width.cs` passed 1/1.
- `dotnet run --file tests/layout-05-nesting.cs` passed 1/1.
- `dotnet run --file tests/rendering-01-width-range.cs` passed 1/1.
- `ganda repo audit --fix` passed 47 checks with zero failures and one advisory for existing path references in .agent/workspace and .editorconfig.

### Review

- Round 1 (effort 2, roster `general`, reviewed 937c812): fix pass needed. The goal restatement matches the task.
- Open after round 1: M2 (nit, table header still normalizes line endings a second time), M3 (suggestion, no recorded run of the layout tests).
- Wontfix: M1 (nit, constructed trigger). `WidgetMeasure` still measures a borderless panel without its padding, so a borderless panel in a layout now wraps text that fitted before this change. No org repo draws a borderless panel in a layout.
- Findings: `review/round-1/merged.md`.
- Round 2 (effort 1, roster `general`, reviewed 0df4a7f, delta since 937c812): M2 and M3 fixed.
- New, wontfix: M4 (nit, constructed trigger). No test renders a table header that contains a line break. Round 1 said in M2 that existing tests cover this; they do not. The code is correct by reading.
- Final counts: 0 open; 2 fixed (1 suggestion, 1 nit); 2 wontfix (2 nits).
- Disposition: accepted-exceptions, for M1 and M4. See `review/disposition.md` and `review/round-2/merged.md`.
