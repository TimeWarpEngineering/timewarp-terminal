# Tidy `AnsiStringUtils`

## Description

The repository review found the problems below. This task fixes them together.

## Depends on

- 067

## Checklist

- [x] **RR-ansi-text-07:** One type for the open style state.
- [x] **RR-ansi-text-09:** Publish the truncation helpers that ganda had to rewrite.
- [x] **RR-ansi-text-12:** Remove 1.0 release history and generated-looking local names.

## What to do

Tidy `AnsiStringUtils`. Put the open style and link state in one private type. Publish one truncation method that takes a `TruncateMode`, `Middle` included. Remove the 1.0 history and the `other2…` names in Core.

## Findings

### RR-ansi-text-07

- **Where:** `widgets/ansi-string-utils.cs:228-274,330-372`;
  `widgets/ansi-string-utils.wrap.cs:57-59,149-172,286-326,336-345,424-444`
- **Fix:** a private `AnsiState` class with `Apply(code)`, `AppendClose(builder)`, and
  `AppendOpen(builder)`. The `ref` parameters and the repeated blocks go away.

### RR-ansi-text-09

- **Where:** `widgets/ansi-string-utils.cs:225,286` (internal); `widgets/table-widget.layout.cs:322-361`
  (private, with the ellipsis and the Start, Middle, and End modes)
- **Fix:** move `TruncateWithEllipsis` and `TruncateMiddle` from `Table` to `AnsiStringUtils` as one
  public method that takes a `TruncateMode`. Table and ganda then share it, and ganda can delete
  most of `TerminalCells`.

### RR-ansi-text-12

- **Where:** `ansi-colors.cs:14-16`; `ansi-hyperlink-extensions.cs:15-17`;
  `widgets/ansi-string-utils.cs:294-353`
- **Fix:** delete the history sentences and keep the mapping rule. Splitting the two passes of
  `TakeVisibleFromEnd` into two methods lets each use a plain name.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T19 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
