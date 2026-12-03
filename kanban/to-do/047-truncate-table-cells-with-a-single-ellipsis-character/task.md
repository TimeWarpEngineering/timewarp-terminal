# Truncate table cells with a single ellipsis character

## Description

The table widget marks a truncated cell with three ASCII dots (`...`). Use the single
ellipsis character `…` (U+2026) instead. It is one terminal cell wide, so every truncated
cell shows two more characters of its content: `Timewa...` becomes `Timewarp…`, and
`2026-12-02 1...` becomes `2026-12-02 10…`.

Call sites, all in `source/timewarp-terminal/widgets/`:

- `table-widget.layout.cs`, `TruncateWithEllipsis`: the `maxWidth <= 3` guard that returns
  only dots, and the `Start`, `End`, and default arms that use `"..."` with `maxWidth - 3`.
- `table-widget.layout.cs`, `TruncateMiddle`: `availableWidth = maxWidth - 3` and the
  `"..."` between the two halves.
- `table-column.cs`, `MinWidth` XML doc: "defaults to 4 to allow for `...` truncation",
  and wherever that default of 4 is applied.

## Requirements

- The truncation marker is `…` (U+2026) in all three modes: `Start`, `Middle`, `End`.
- The marker counts as one visible column. Kept content is `maxWidth - 1` columns, split
  for `Middle` the same way as today (the extra column goes to the start half).
- Keep the marker in one named constant, so the width arithmetic reads from it and not
  from a literal 1 or 3.
- The narrow-width guard follows the new marker width: a cell too narrow for one content
  character plus the marker renders as the marker alone, never wider than `maxWidth`.
- The default minimum column width drops from 4 to 2 (one content character plus the
  marker). Update the `MinWidth` XML doc to match.
- The marker stays plain (unstyled), as the existing comment in `TruncateWithEllipsis`
  describes.
- Text that fits is returned unchanged, as today.

## Checklist

- [ ] Replace `"..."` with the single-character marker in `TruncateWithEllipsis` and `TruncateMiddle`
- [ ] Update the width arithmetic and the narrow-width guard
- [ ] Lower the default minimum column width to 2 and fix the `MinWidth` XML doc
- [ ] Update the tests that assert on truncated output (`tests/table-widget-03-styling.cs`, `tests/table-widget-05-shrink.cs`, `tests/table-widget-07-grow.cs`, and any other the change breaks)
- [ ] Add or adjust a test for each mode (`Start`, `Middle`, `End`) and for the narrow-width guard
- [ ] Update `readme.md` if it shows truncated output

## Acceptance criteria

- A truncated cell ends (or starts, or is split) with exactly one `…` and its visible
  width equals the column width.
- No `"..."` truncation literal remains under `source/timewarp-terminal/widgets/`.
- `./bin/dev build` and `./bin/dev test` pass.

## Notes

- Package version is 2.0.0-beta.3, so the visible output change needs no compatibility switch.
- Seen in the `ganda kanban` Done table, where task titles and the Completed timestamp are cut with `...`.
- why: Steven 2026-12-03, "is there a single character that we could use for continuation instead of `...`?"
