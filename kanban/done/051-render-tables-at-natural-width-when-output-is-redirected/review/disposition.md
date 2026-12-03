# Disposition — task 051

**Date:** 2026-12-03
**Outcome:** accepted-exceptions
**Rounds:** 1
**Final open count:** 0

## Summary

The product change meets the task: `WriteTable` (all four `ITerminal` extensions and all four
static `Terminal` overloads) renders `Table.RenderNatural()` when output is redirected and
`Render(WindowWidth)` on a terminal; `RenderNatural()` is content width capped by `MaxWidth`
with no shrink, drop, grow, or expand; `Render(int)` is unchanged. No bugs were found. One
record gap (no `./bin/dev test` in Results) is accepted because CI runs the full suite before
the walk merges. One Results nit was fixed in the kitchen.

## Exception log

| ID | Severity | Rationale | Decided by |
|----|----------|-----------|------------|
| M1 | suggestion | CI runs the full test job and the walk waits for green CI before merge; no other test drives a table with redirected output | review oracle |

## Escalations

- None.
