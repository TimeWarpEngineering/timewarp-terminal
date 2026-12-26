# Write no widget colors where color is not supported

## Description

`BorderColor`, `HeaderColor` and `Rule.Color` are written even when the output goes to a file or `NO_COLOR` is set. The `ConsoleColor` arguments of the same methods do check. Use one rule: remove color codes where widget lines are written to a terminal that does not support color.

## Depends on

- 078

## Evidence

RR-widgets-15 in `repo-review/disposition.md` of task 065.

## Checklist

- [ ] Remove the color codes in the shared line writer when `SupportsColor` is false.
- [ ] Keep `Render()` as it is. It returns the colors, so a caller can still get them.
- [ ] Test redirected output and `NO_COLOR` for a table, a panel and a rule, with a colored cell.
- [ ] State the rule in the Design region of the line writer.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Decision 7 of the repository review in task 065. Steven asked on 2026-12-26 to take the suggestions of the reviews. The options and reasons are in `rfc/rfc.md` there.
