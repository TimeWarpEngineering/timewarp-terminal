# Let each widget measure itself

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 086
- 096

## Decisions

- Layout moves into the main package, and the separate package ends.

## Checklist

- [ ] **RR-layout-07:** Let each widget measure itself, and replace the leaf kind enum.
- [ ] **RR-layout-03:** A widget drawn wider than its box pushes the rest of the row right (constructed trigger).
- [ ] **RR-layout-04:** A table with too little room disappears without a sign (constructed trigger).
- [ ] **RR-layout-05:** A one-cell text box drops an emoji written with U+FE0F (constructed trigger).
- [ ] **RR-layout-12:** Documentation drift: the readme states the wrong minimum width.
- [ ] **RR-core-io-13:** TypeStemIdentifierAttribute should be internal.
- [ ] **RR-x-02:** No test checks the basic rendering rules over a range of widths.

## What to do

Let each widget measure itself. One contract gives the smallest width, the natural width, and a render at an exact width. It replaces the leaf enum, most of `WidgetMeasure`, and `InternalsVisibleTo`. It also stops overflow, vanishing tables, and dropped emoji. Correct the minimum width in the readme. Drop the false attribute reasons in Layout; if Layout stays separate, it gets its own internal attribute. Add the exact-width and "every item draws something" rules to the task 067 test file.

## Findings

### RR-layout-07

- **Where:** `layout-item.cs:19-58`; `widget-measure.cs:20-226`; `layout-builder.cs:80-220,270-291`
- **Fix:** a small public contract in Core with a minimum width, a natural width, and a render at an exact
  width, implemented by `Panel`, `Table`, `Rule`, and a text item. Then the enum, the payloads, most of
  `WidgetMeasure`, and `InternalsVisibleTo` go away, and the overloads for built widgets become one.

### RR-layout-03

- **Where:** `layout-canvas.cs:77-83`; `widget-measure.cs:84-98` (`RenderLeaf`);
  `widgets/panel-widget.cs:124`; `widgets/rule-widget.cs:63`
- **Fix:** render a leaf at exactly the solved width. The widget's own `Width` has already been used as
  the preferred size in `ResolveFixedWidth`. An internal render that takes the exact width is enough.

### RR-layout-04

- **Where:** `widget-measure.cs:10-12` (the rule), `:191-194` (`GetTableMinWidth`);
  `widgets/table-widget.cs:188-192`
- **Fix:** have `Table` report the smallest width at which it still renders, and use that as the minimum.
  It already knows its column overhead and which columns may be dropped. RR-layout-07 gives this method a
  home.

### RR-layout-05

- **Where:** `widget-measure.cs:105-120` (`GetTextMinWidth`)
- **Fix:** measure text elements with `UnicodeWidth.GetTextWidth`. The local is already called
  `maxGrapheme`.

### RR-layout-12

- **Where:** `readme.md:40`
- **Fix:** say that a panel keeps its borders, padding, and one content cell. Describe tables once
  RR-layout-04 is settled.

### RR-core-io-13


### RR-x-02

- **Where:** `tests/table-widget-08-shrink-drop.cs:277`; `tests/table-widget-10-column-roles.cs:175,209,242`;
  `tests/table-widget-11-word-wrap.cs:183`
- **Fix:** one test file that builds tables, panels, and layouts from a fixed random seed and checks these
  rules at every width in a range. Add each rule together with the fix it covers, so the suite stays green.
  It also settles whether `TrimToContainer` is ever needed (RR-widgets-08), and it can look for the cause of
  the 70 over-wide layouts that RR-layout-02 left open.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T35 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
