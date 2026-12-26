## Session

- Implementation (2026-12-27), task 075 in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:31:00Z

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
