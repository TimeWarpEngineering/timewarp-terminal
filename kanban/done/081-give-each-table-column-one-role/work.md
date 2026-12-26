## Goal (implementer restatement)

- Give each table column one role (key, text, or content).
- RR-widgets-11 Replace Grow, Shrink, and DropPriority with one column role.
- ColumnDrop becomes the only way to state drop order.
- AssignSlot becomes a switch over role and pass. The Grow with Shrink = false case goes away.
- The four Add…Column methods differ in one argument and their defaults.
- RR-widgets-04 AddKeyColumn loses minWidth. Keep the one-cell stop.
- Keep AddColumn(string), which Jaribu calls.
- Check that each place still looks as described before changing it.
- Change only what this card names. Stop before a release.

## Session

Confirmed both findings in the claimed tree. The key builder stored MinWidth but the width passes used natural width and then one cell.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T22:14:08Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 6af3ae92-66bc-413c-8137-244b4ff80e56, max-turns 120, artifacts verdict.json — 2026-12-26T22:16:15Z
- Fix pass for round 1 covers the redundant minimum check (M1), test terminology (M2) and public exception documentation (M3).
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T22:19:34Z

## Results

Table columns now use one width role (Content, Key or Text) and a named ColumnDrop rank. The builder and layout share these settings, so a column cannot both request spare width and refuse to shrink. AddColumn(string) still creates a content column. AddKeyColumn now takes maxWidth immediately after alignment. Callers using the removed flags, raw priorities or key minWidth must update their calls. The sample, README and terminal skill show the new API.

The remainder split keeps its maximum check. Text columns start at their floor, so adding spare cells cannot violate the minimum. Test comments use role names and the API docs describe undefined role and drop values.

### How to validate

Smoke — Run the following commands in order. Render a table with a key, text, content and optional columns at wide and narrow widths.

Expect — Optional columns disappear by rank, rightmost first on ties. Text shares spare space. Keys hold their capped natural widths until other columns reach their floors, then narrow to one cell. A wider render restores dropped columns.

Initial implementation

- `./bin/dev build` passed with zero errors and warnings after correcting the property names for TWA0023.
- `dotnet run --file tests/rendering-01-width-range.cs` passed 8 tests.
- `dotnet run --file tests/table-widget-04-column-widths.cs` passed 7 tests.
- `dotnet run --file tests/table-widget-07-grow.cs` passed 11 tests.
- `dotnet run --file tests/table-widget-08-shrink-drop.cs` passed 12 tests.
- `dotnet run --file tests/table-widget-09-natural-width.cs` passed 6 tests.
- `dotnet run --file tests/table-widget-10-column-roles.cs` passed 10 tests.
- `ganda repo audit --fix` passed 47 checks with zero failures. The existing `written-paths` advisory concerns the unmatched `[_Imports.cs]` section at `.editorconfig:11`.

Round 1 fixes

- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/table-widget-07-grow.cs` passed 11 tests.
- `dotnet run --file tests/table-widget-08-shrink-drop.cs` passed 12 tests.
- `dotnet run --file tests/table-widget-09-natural-width.cs` passed 6 tests.
- `dotnet run --file tests/table-widget-12-max-lines.cs` passed 8 tests.
- `ganda repo audit --fix` passed 46 checks with zero failures. The two notices concern task 096 in a separate live walk and one unmatched written path.

### Review disposition

- Two rounds with the `general` reviewer (effort 2, then effort 1).
- Disposition: accepted-exceptions. Zero findings are open.
- Fixed: M1 (suggestion), M2 (nit) and M3 (nit).
- Wontfix: M4 (nit). A reworded comment at `tests/table-widget-07-grow.cs:211` says the Branch column gets just enough space. At width 100 it gets 53 cells for 21 cells of content. The old comment was also wrong, and a full correction would change the test's width, which this card does not name. The reviewer decided this.
- Records: `review/review-framework.md`, `review/round-1/merged.md` and `review/round-2/merged.md` (written by the host).

## Review

- Round 1: Blocked — open M1, M2, M3
- Round 2: Done
