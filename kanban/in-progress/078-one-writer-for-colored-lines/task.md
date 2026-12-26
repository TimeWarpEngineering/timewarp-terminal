# One writer for colored lines

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 071

## Decisions

- Widget colors follow `SupportsColor`.

## Checklist

- [x] **RR-widgets-07:** One colored-line writer instead of four, and one route per widget.
- [x] **RR-core-io-11:** Six colored writers repeat one decision.
- [x] **RR-ansi-text-10:** Hyperlink API states one decision six times and has no consumer.

## What to do

One writer for colored lines. Widgets share one internal line writer built on `WithStyle`, and the six plain-text color overloads share one helper. Links use one internal `Format`, and `AnsiHyperlinks` becomes internal. Facade widget methods call their extension method. Keep the color arguments and the short `WriteTable` and `WritePanel` overloads. Layout uses the public `WithStyle`, which works for every outcome of decision 2.

## Findings

### RR-widgets-07

- **Where:** `terminal-table-extensions.cs:132-155`; `terminal-panel-extensions.cs:190-213`;
  `source/timewarp-terminal/terminal-static.widgets.cs:213-237`;
  `source/timewarp-terminal-layout/terminal-layout-extensions.cs:64-91`
- **Fix:** one internal `WriteLines(ITerminal, string[], ConsoleColor?, ConsoleColor?)` in Core.
  Layout can call it through the existing `InternalsVisibleTo`. Make every facade widget method a
  one-line call to the extension, and delete the shorter overload of each pair. If RR-widgets-13
  removes the color arguments, the writer disappears too.

### RR-core-io-11


### RR-ansi-text-10

- **Where:** `terminal-hyperlink-extensions.cs:50-95`; `terminal-static.widgets.cs:297-347`;
  `ansi-hyperlink-extensions.cs:34-39,59,100`; `widgets/ansi-string-utils.cs:38`
- **Fix:** one internal `Format(ITerminal, url, displayText)`. The two extension methods become one
  line each, and the facade methods call the extensions, as RR-widgets-07 proposes for the other
  widgets. `AnsiHyperlinks` can then be internal, because `string.Link` covers `CreateLink`. Whether
  to keep the feature without a consumer is the owner's decision.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T13 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
