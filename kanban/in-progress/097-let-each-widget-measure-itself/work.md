## Goal (implementer restatement)

- Layout moves into the main package, and the separate package ends.
- **RR-layout-07:** Let each widget measure itself, and replace the leaf kind enum.
- **RR-layout-03:** A widget drawn wider than its box pushes the rest of the row right (constructed trigger).
- **RR-layout-04:** A table with too little room disappears without a sign (constructed trigger).
- **RR-layout-05:** A one-cell text box drops an emoji written with U+FE0F (constructed trigger).
- **RR-layout-12:** Documentation drift: the readme states the wrong minimum width.
- **RR-core-io-13:** TypeStemIdentifierAttribute should be internal.
- **RR-x-02:** No test checks the basic rendering rules over a range of widths.
- Let each widget measure itself.
- One contract gives the smallest width, the natural width, and a render at an exact width.
- It replaces the leaf enum, most of `WidgetMeasure`, and `InternalsVisibleTo`.
- It also stops overflow, vanishing tables, and dropped emoji.
- Correct the minimum width in the readme.
- Drop the false attribute reasons in Layout; if Layout stays separate, it gets its own internal attribute.
- Add the exact-width and "every item draws something" rules to the task 067 test file.
- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

2026-12-27 — Task 097 in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T22:40:05Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 068fd9b2-7d7d-434c-8beb-65318aa049d9, max-turns 120, artifacts verdict.json — 2026-12-26T22:42:54Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T22:51:43Z

## Review

- Round 1: Blocked — open M1, M2
- Fix pass 2 — Updated the Design regions in Layout and IWidget (M1) and ran the requested regression files plus the width sweep (M2).
- Round 2: Done
## Notes

- Layout already ships in TimeWarp.Terminal. TypeStemIdentifierAttribute is internal and only the test assembly has friend access. Removed the false public-contract reasons from internal layout members. The remaining annotations protect public named arguments.
- The separate Layout readme is gone. Documented panel and table minimums in the main readme. Standalone table rendering still returns no lines below the minimum or with no visible columns.
- Text uses the same ReadGrapheme and GetGraphemeWidth primitives as UnicodeWidth.GetTextWidth. A repeated widget has a separate layout node for each placement.
- Replacing the concrete Item overloads with IWidget requires callers to recompile and use widget for the named argument. Builder callbacks and standalone Render calls keep their behavior.
- Task 096 already verified that the table fitter reaches TrimToContainer. The width sweep here checks the minimum after optional columns drop.

## Results

Panels, tables, rules, and text now report their own sizes through IWidget and render at the width flexbox assigns. This keeps adjacent items aligned when a preferred width shrinks, reserves enough space for visible table columns, and preserves emoji with a variation selector. The readme explains when a row can extend past the terminal edge.

### Review disposition

- Clean after 2 rounds. Round 1 ran at effort 2 and round 2 at effort 1, both with the general reviewer.
- Final counts: 2 suggestions fixed (M1, M2), 0 open, 0 wontfix. No bugs or nits were raised.
- Records: `review/review-framework.md`, `review/round-1/`, `review/round-2/`.

### How to validate

- Smoke — Build a row with a wide panel, a titled rule, a two-column table, a heart with U+FE0F, and a final text marker. Sweep widths from 1 to 64.
- Expect — Every marker remains visible. Each line ends at the container edge or the rightmost overflowing box on that line. The heart occupies two cells.

#### Initial implementation

- `./bin/dev build` passed with zero warnings and errors after correcting a type-stem identifier.
- `dotnet run --file tests/rendering-01-width-range.cs` passed all 10 tests after correcting the test string and the expected extent of lines below short widgets.
- `ganda repo audit --fix` passed 46 checks with zero failures. Advisories concern the live task 089 and the existing unmatched `[_Imports.cs]` entry in .editorconfig.

#### Fix pass 2 — 216 tests passed across 29 files

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/layout-01-basic.cs` passed 1/1.
- `dotnet run --file tests/layout-02-row-column.cs` passed 2/2.
- `dotnet run --file tests/layout-03-grow.cs` passed 1/1.
- `dotnet run --file tests/layout-04-wrap.cs` passed 1/1.
- `dotnet run --file tests/layout-05-nesting.cs` passed 3/3.
- `dotnet run --file tests/layout-06-emoji-ansi.cs` passed 1/1.
- `dotnet run --file tests/layout-07-rounding.cs` passed 3/3.
- `dotnet run --file tests/layout-08-min-width.cs` passed 1/1.
- `dotnet run --file tests/layout-09-terminal-extensions.cs` passed 4/4.
- `dotnet run --file tests/layout-10-widgets.cs` passed 1/1.
- `dotnet run --file tests/panel-widget-01-basic.cs` passed 23/23.
- `dotnet run --file tests/panel-widget-02-terminal-extensions.cs` passed 10/10.
- `dotnet run --file tests/panel-widget-03-word-wrap.cs` passed 10/10.
- `dotnet run --file tests/rule-widget-01-basic.cs` passed 11/11.
- `dotnet run --file tests/rule-widget-02-terminal-extensions.cs` passed 9/9.
- `dotnet run --file tests/terminal-static-05-widgets.cs` passed 16/16.
- `dotnet run --file tests/table-widget-01-basic.cs` passed 10/10.
- `dotnet run --file tests/table-widget-02-borders.cs` passed 6/6.
- `dotnet run --file tests/table-widget-03-styling.cs` passed 11/11.
- `dotnet run --file tests/table-widget-04-column-widths.cs` passed 7/7.
- `dotnet run --file tests/table-widget-05-shrink.cs` passed 16/16.
- `dotnet run --file tests/table-widget-06-emoji.cs` passed 3/3.
- `dotnet run --file tests/table-widget-07-grow.cs` passed 11/11.
- `dotnet run --file tests/table-widget-08-shrink-drop.cs` passed 12/12.
- `dotnet run --file tests/table-widget-09-natural-width.cs` passed 6/6.
- `dotnet run --file tests/table-widget-10-column-roles.cs` passed 10/10.
- `dotnet run --file tests/table-widget-11-word-wrap.cs` passed 9/9.
- `dotnet run --file tests/table-widget-12-max-lines.cs` passed 8/8.
- `dotnet run --file tests/rendering-01-width-range.cs` passed 10/10.
- `ganda repo audit --fix` passed 47 checks with zero failures and one advisory for the existing unmatched `[_Imports.cs]` entry in .editorconfig.
