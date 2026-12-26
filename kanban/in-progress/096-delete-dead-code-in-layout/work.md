## Goal (implementer restatement)

- **RR-layout-10:** Delete dead code in the engine and builder.
- **RR-layout-06:** A nested row or column cannot take flex options.
- **RR-ansi-text-12:** Remove 1.0 release history and generated-looking local names.
- **RR-widgets-08:** Two of the width-solver steps do nothing.
- Delete dead code in Layout. Follow the list in `disposition.md` for RR-layout-10.
- Remove the nested `Grow` branch and correct the Purpose region.
- Rename the `other2…` local.
- If Layout moves into Core, use Core's `ToCell`.
- Delete `isRoot`, `LaidOutLeaf.Leaf`, and `LayoutBuilder.ToLayout`.
- Delete the `yogaHeight` preference and keep the pass 2 height pin.
- Keep the node-to-leaf lookup. Fill it in pass 2 and delete the loop that inverts it.
- Delete the `height <= 0` return.
- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.
- In pass 2, fill the node-to-leaf dictionary directly.
- Delete the history sentences and keep the mapping rule.
- Settle the `TrimToContainer` claim first with a sweep over widths and column flags that asserts it is never entered.
- Delete both, and `AddSpareCells` with RR-widgets-01.

## Session

- Implementation of task 096 on 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T22:27:17Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 27d9bd36-0149-45bd-ab0f-1b6b4fea406e, max-turns 120, artifacts verdict.json — 2026-12-26T22:28:47Z

## Spec corrections

- “Two of the width-solver steps do nothing.” Task 065's disposition revises this to one. The current solver already runs one unpinned pass per attempt. Its spare-cell correction already respects Grow and caps.
- “Delete both, and `AddSpareCells` with RR-widgets-01.” Keep the live corrections. Before changing production behavior I made positive excess throw at entry to `TrimToContainer` and ran `dotnet run --file tests/rendering-01-width-range.cs`. The seed-68 sweep in `Should_fit_columns_and_measure_only_visible_content` reached the guard with 11 excess cells. I removed the probe and kept the fallback.

## Review

- Round 1: Done

## Notes

- The snapshot's nested-only Grow branch is already gone. Nested rows and columns use default options with shrink 1 in pass 1. The shared Grow check still serves leaves.
- The ANSI files already omit the release history, retain the color mapping and split prefix measurement out of `TakeVisibleFromEnd`. The remaining generated name was in the canvas.
- No repository C# caller uses the removed public `ToLayout()` alias. Callers can use `Build()`.

## Results

Layout now records each leaf's pinned dimensions and rendered lines directly against its second-pass node. This removes two tree walks, the reverse lookup construction and redundant height reads. Layout and tables share one cell conversion. The change also removes the unused `ToLayout()` alias and canvas guard, clarifies leaf flex options and keeps the table overflow correction exercised by the width sweep.

### How to validate

Smoke by running the layout, table and terminal widget files below, including the seeded width sweep. Expect nested and growing leaves to tile at integer coordinates, explicit heights to clip or pad content, and table rows to fit the available width across column flags and caps.

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/layout-01-basic.cs` passed (1).
- `dotnet run --file tests/layout-02-row-column.cs` passed (2).
- `dotnet run --file tests/layout-03-grow.cs` passed (1).
- `dotnet run --file tests/layout-04-wrap.cs` passed (1).
- `dotnet run --file tests/layout-05-nesting.cs` passed (3).
- `dotnet run --file tests/layout-06-emoji-ansi.cs` passed (1).
- `dotnet run --file tests/layout-07-rounding.cs` passed (3).
- `dotnet run --file tests/layout-08-min-width.cs` passed (1).
- `dotnet run --file tests/layout-09-terminal-extensions.cs` passed (4).
- `dotnet run --file tests/layout-10-widgets.cs` passed (1).
- `dotnet run --file tests/rendering-01-width-range.cs` passed (8).
- `dotnet run --file tests/table-widget-01-basic.cs` passed (10).
- `dotnet run --file tests/table-widget-02-borders.cs` passed (6).
- `dotnet run --file tests/table-widget-03-styling.cs` passed (11).
- `dotnet run --file tests/table-widget-04-column-widths.cs` passed (7).
- `dotnet run --file tests/table-widget-05-shrink.cs` passed (16).
- `dotnet run --file tests/table-widget-06-emoji.cs` passed (3).
- `dotnet run --file tests/table-widget-07-grow.cs` passed (12).
- `dotnet run --file tests/table-widget-08-shrink-drop.cs` passed (12).
- `dotnet run --file tests/table-widget-09-natural-width.cs` passed (6).
- `dotnet run --file tests/table-widget-10-column-roles.cs` passed (10).
- `dotnet run --file tests/table-widget-11-word-wrap.cs` passed (9).
- `dotnet run --file tests/table-widget-12-max-lines.cs` passed (8).
- `dotnet run --file tests/terminal-static-05-widgets.cs` passed (16).
- `dotnet run --file tests/terminal-static-06-color.cs` passed (14).
- `ganda repo audit --fix` passed with 47 checks passing, zero failures and one advisory for the existing unmatched `[_Imports.cs]` pattern at `.editorconfig:11`.

### Review disposition

- Round 1, effort 2, roster `general`, on commit d442553: 0 findings (bug 0, suggestion 0, nit 0).
- Disposition: `clean`. No exceptions or escalations.
- The restatement matches the task. Both spec corrections agree with the RR-widgets-08 entry in task 065's `disposition.md`.
- Files: `review/review-framework.md` and `review/round-1/`.
