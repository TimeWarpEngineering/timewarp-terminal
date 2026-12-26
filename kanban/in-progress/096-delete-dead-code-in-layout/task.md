# Delete dead code in Layout

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 068
- 095

## Decisions

- Layout moves into the main package, and the separate package ends.

## Checklist

- [ ] **RR-layout-10:** Delete dead code in the engine and builder.
- [ ] **RR-layout-06:** A nested row or column cannot take flex options.
- [ ] **RR-ansi-text-12:** Remove 1.0 release history and generated-looking local names.
- [ ] **RR-widgets-08:** Two of the width-solver steps do nothing.

## What to do

Delete dead code in Layout. Follow the list in `disposition.md` for RR-layout-10. Remove the nested `Grow` branch and correct the Purpose region. Rename the `other2…` local. If Layout moves into Core, use Core's `ToCell`.

## Findings

### RR-layout-10

- **Where:** | Code | Why it is dead |
  |------|----------------|
  | `isRoot`, `layout-engine.cs:123,152,162,198` | passed through both builders and then discarded with `_ = isRoot` |
  | `LaidOutLeaf.Leaf`, `layout-engine.cs:20,303` | set, never read |
  | `yogaHeight`, `layout-engine.cs:293-299` | the leaf's height was set to the same number at `:177` |
  | `nodeToLeaf`, `layout-engine.cs:271-276` | inverts a dictionary that nothing reads the other way in pass 2 |
  | `height <= 0`, `layout-canvas.cs:33-36` | every box is at least 1 high, and the root has no fixed height that could push Y below 0 (by reading) |
  | `LayoutBuilder.ToLayout`, `layout-builder.cs:268` | an alias of `Build` with no caller |
- **Fix:** delete them. In pass 2, fill the node-to-leaf dictionary directly. The four dictionaries keyed
  by leaf can become one record per leaf with its width, height, and lines.

### RR-layout-06

- **Where:** `flex-item-builder.cs:6`; `layout-builder.cs:227-258`; `layout-engine.cs:141`
- **Fix:** add `Row(flex, configure)` and `Column(flex, configure)`. If nesting should stay this simple,
  delete the engine branch and correct the Purpose region.

### RR-ansi-text-12

- **Where:** `ansi-colors.cs:14-16`; `ansi-hyperlink-extensions.cs:15-17`;
  `widgets/ansi-string-utils.cs:294-353`
- **Fix:** delete the history sentences and keep the mapping rule. Splitting the two passes of
  `TakeVisibleFromEnd` into two methods lets each use a plain name.

### RR-widgets-08

- **Where:** `table-widget.widths.cs:237-245` (second `RunFlexPass`); `:63-67` with
  `table-widget.widths.cells.cs:122-151` (`TrimToContainer`)
- **Fix:** delete both, and `AddSpareCells` with RR-widgets-01. Settle the `TrimToContainer` claim
  first with a sweep over widths and column flags that asserts it is never entered.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T34 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
