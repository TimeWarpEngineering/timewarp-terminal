# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** branch `task/056-update-outdated-nu-get-packages` vs merge-base `ec36d4759c999f3169681b7f202d078136d0e9e1`. Product diff plus the implementer `## Results` and `### How to validate` record. Gates were not re-run.

## Summary

The product diff changes only the five `PackageVersion` pins the task names: Microsoft.CodeAnalysis.NetAnalyzers 11.0.100 → 11.0.101, TimeWarp.Build.Tasks 2.0.1-beta.2 → 2.0.1-beta.3, TimeWarp.SourceGenerators 1.0.0-beta.21 → 1.0.0-beta.22, TimeWarp.Builder 2.1.0-beta.1 → 2.1.0-beta.2, and TimeWarp.Flexbox 2.0.0-beta.3 → 2.0.0-beta.4. Central package management is the only version source. `source/timewarp-terminal/timewarp-terminal.csproj` and `source/timewarp-terminal-layout/timewarp-terminal-layout.csproj` keep versionless `PackageReference` items, so the new Builder and Flexbox pins are what those packages will flow to consumers. The diff adds no suppression, no `#pragma`, and no other product file. Recorded `./bin/dev build` is 0 warnings and 0 errors, which covers the analyzer, build-task, and source-generator pins under `TreatWarningsAsErrors`. Recorded `ganda nuget outdated` says all 15 packages are up to date. The required `./bin/dev test` result is absent. The Goal restatement narrowed that requirement to the Builder and Flexbox consumer runfiles, and Results record 27 of the 54 `tests/*.cs` files.

## Issues

### Issue 1 — Severity: bug
- File: kanban/in-progress/056-update-outdated-nu-get-packages/task.md:32
- Description: The task requires `./bin/dev build` and `./bin/dev test` to pass. `./bin/dev test` (`tools/dev-cli/endpoints/test.cs:130`) runs every top-level `tests/*.cs` runfile and has no file filter. There are 54 such files. Results record a clean build and 27 runfiles (layout 01–10, table-widget 01–12, panel-widget 01–03, rule-widget 01–02). The other 27 are not recorded, including `tests/terminal-static-05-widgets.cs`, the ansi-string, hyperlink, stream-access, plain-main, and terminal-static files. `TimeWarp.Terminal` references `TimeWarp.Builder`, so those runfiles sit in the blast radius of the Builder pin. The checklist item for `./bin/dev test` is still open. The Goal restatement replaced the full suite with "the tests that cover the consumers of Builder and Flexbox" and left `./bin/dev test` to CI. This review did not run `./bin/dev test`; a missing required result is the finding.
- Suggestion: From the repo root, run `./bin/dev test` and record its result under `## Results`. Check the checklist item only when that command passes. A hand-picked subset does not meet the requirement.
- Status: open
