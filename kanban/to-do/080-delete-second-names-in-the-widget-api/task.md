# Delete second names in the widget API

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-widgets-13:** Delete widget API that has no consumer.
- [ ] **RR-widgets-14:** One glyph record instead of eleven switches.

## What to do

Delete second names in the widget API:. `ToTable()`, `ToPanel()`, `ToRule()`, `Expand`, and `HeaderColor`. Replace the `BoxChars` switches with one internal glyph record, and make `LineChars` internal. Keep `ShowRowSeparators`.

## Findings

### RR-widgets-13

- **Where:** | Member | Location | Uses outside this repository |
  |--------|----------|------------------------------|
  | `ToTable()`, `ToPanel()`, `ToRule()` | `table-builder.cs:357`, `panel-widget.cs:390`, `rule-widget.cs:182` | none; each only calls `Build()` |
  | `Expand` | `table-widget.cs:84` | none; ignored for borderless tables and when any column grows |
  | `HeaderColor` | `table-column.cs:104` | none; callers can style the header text |
  | `ConsoleColor` arguments on `WriteTable` and `WritePanel` | both extension files, `terminal-static.widgets.cs` | none |
  | `ShowRowSeparators`, `TruncateMode.Middle` | `table-widget.cs:75`, `truncate-mode.cs:30` | none |
  | `BoxChars`, `LineChars` as public types | `box-chars.cs`, `line-style.cs` | none |
- **Fix:** delete the three `To…()` aliases, `Expand`, and `HeaderColor`; make `BoxChars` and
  `LineChars` internal. The color arguments, `ShowRowSeparators`, and `TruncateMode.Middle` are
  ordinary features, so removing them is the owner's decision. The search does not
  cover repositories that are not checked out here.

### RR-widgets-14

- **Where:** `box-chars.cs:19-184`
- **Fix:** one internal `BorderGlyphs` record with a value per style and a single switch without a
  catch-all arm. `RenderWithBorder` (`table-widget.layout.cs:59-69`) then reads one value instead of
  making eleven calls.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T15 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
