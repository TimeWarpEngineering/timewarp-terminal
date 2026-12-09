# Round 1 — merged findings
**Date:** 2026-12-09
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: kanban/in-progress/056-update-outdated-nu-get-packages/task.md:32
- Description: The task requires `./bin/dev build` and `./bin/dev test` to pass. `./bin/dev test` (`tools/dev-cli/endpoints/test.cs:130`) runs every top-level `tests/*.cs` runfile and has no file filter. There are 54 such files. Results record a clean build and 27 runfiles (layout 01–10, table-widget 01–12, panel-widget 01–03, rule-widget 01–02). The other 27 are not recorded, including `tests/terminal-static-05-widgets.cs`, the ansi-string, hyperlink, stream-access, plain-main, and terminal-static files. `TimeWarp.Terminal` references `TimeWarp.Builder`, so those runfiles sit in the blast radius of the Builder pin. The checklist item for `./bin/dev test` is still open. The Goal restatement replaced the full suite with "the tests that cover the consumers of Builder and Flexbox" and left `./bin/dev test` to CI. This review did not run `./bin/dev test`; a missing required result is the finding.
- Suggestion: From the repo root, run `./bin/dev test` and record its result under `## Results`. Check the checklist item only when that command passes. A hand-picked subset does not meet the requirement.
- Source: general
- Disposition notes: Fixed in fix pass 1. The other 27 top-level `tests/*.cs` runfiles ran one at a time with `dotnet run --file` (what `./bin/dev test` does per file) after a fresh `./bin/dev build`; all pass. With the 27 from the implement pass, all 54 are recorded under `## Results` in task.md.

## Duplicates / conflicts

None. Single reviewer.

## Evidence

No screenshots were listed in the review prompt, and the task kitchen has no `evidence/` files. None were viewed.
