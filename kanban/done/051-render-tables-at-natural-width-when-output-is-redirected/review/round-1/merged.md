# Round 1 — merged findings
**Date:** 2026-12-03
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 1 |
| nit | 0 | 1 | 0 |

## Issues

### M1 — Severity: suggestion — Status: wontfix
- File: kanban/in-progress/051-render-tables-at-natural-width-when-output-is-redirected/task.md:82
- Description: `## Results` does not record `./bin/dev test`, which the acceptance criteria
  name. The Goal restatement narrowed it to "the new test file".
- Suggestion: Record a full test run, or rely on CI.
- Source: general
- Disposition notes: wontfix (review oracle). The repo's CI workflow runs the full test job,
  and the host walk waits for green CI before it merges, so the acceptance gate is still
  enforced before landing. The reviewer also checked which tests can reach the new branch:
  `TestTerminal`/`TestConsole` default `IsOutputRedirected` to `false`, and the only other
  tests that set it to `true` (`console-encoding-01-basic.cs`, `terminal-static-08-streams.cs`)
  write no tables. The narrowed restatement is recorded as a misread under `## Learnings`.

### M2 — Severity: nit — Status: fixed
- File: kanban/in-progress/051-render-tables-at-natural-width-when-output-is-redirected/task.md:75
- Description: The "same rule looks right for panels and layouts" opinion sat in `## Session`,
  not `## Results` as the task asked.
- Suggestion: Carry it into `## Results`.
- Source: general
- Disposition notes: fixed by the review oracle in the kitchen: `## Results` now carries the
  panels/rules/layouts note (kitchen-only edit, no product change).

## Duplicates / conflicts

- None.

## Evidence

- No screenshots were listed for this review; none viewed. The change is a library render
  path with no product page.
