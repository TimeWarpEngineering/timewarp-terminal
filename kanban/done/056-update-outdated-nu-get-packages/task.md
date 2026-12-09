# Update outdated NuGet packages

## Description

`ganda nuget outdated` on 2026-12-09 reports five packages behind, all patch-level.
Bump each pin in `Directory.Packages.props` to the latest version.

| Package | Current | Target | Use |
|---------|---------|--------|-----|
| Microsoft.CodeAnalysis.NetAnalyzers | 11.0.100 | 11.0.101 | dev-only |
| TimeWarp.Build.Tasks | 2.0.1-beta.2 | 2.0.1-beta.3 | dev-only |
| TimeWarp.SourceGenerators | 1.0.0-beta.21 | 1.0.0-beta.22 | dev-only |
| TimeWarp.Builder | 2.1.0-beta.1 | 2.1.0-beta.2 | dependency of `timewarp-terminal` |
| TimeWarp.Flexbox | 2.0.0-beta.3 | 2.0.0-beta.4 | dependency of `timewarp-terminal` and `timewarp-terminal-layout` |

## Goal (implementer restatement)

Move five patch-level package pins in `Directory.Packages.props` to their latest versions
(NetAnalyzers 11.0.101, Build.Tasks 2.0.1-beta.3, SourceGenerators 1.0.0-beta.22,
Builder 2.1.0-beta.2, Flexbox 2.0.0-beta.4). Nothing else changes unless a new analyzer or
generator flags code; such diagnostics get fixed in code, never suppressed.

Acceptance: only those five pins change (plus any required code fixes), the build is clean,
every runfile that `./bin/dev test` runs (all 54 top-level `tests/*.cs` files) passes, and
`ganda nuget outdated` reports nothing outdated.

## Requirements

- Change only the five `PackageVersion` entries in `Directory.Packages.props`, plus whatever
  code a new analyzer or generator version requires to keep the build clean.
- Fix new analyzer warnings in code. Do not suppress them.
- `./bin/dev build` and `./bin/dev test` pass.
- `ganda nuget outdated` reports nothing outdated afterwards.

## Checklist

- [x] Bump the five pins in `Directory.Packages.props`
- [x] `./bin/dev build` is clean
- [x] `./bin/dev test` passes (all 54 runfiles it runs pass locally; see Results)
- [x] `ganda nuget outdated` reports no outdated packages

## Session

- Created: c3fe3d02-9176-48b5-bdf1-5b1f9ef6b2d8 (2026-12-09)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session b6dff37b-c2e0-4460-a3fb-9a2b9f533ac4, max-turns 500, Done — 2026-12-09T11:19:40Z
- Reviewer: grok session 01a25a87-df66-7462-b415-f50af02a0d53 (2026-12-09), effort 1, roster general, max-turns 80
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a25a87-df66-7462-b415-f50af02a0d53, max-turns 80, artifacts general.md, merged.md — 2026-12-09T11:24:56Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 4d6406ad-8a01-4aaf-bc94-506de237763e, max-turns 500, Done — 2026-12-09T11:29:36Z
- Reviewer round 2: grok session 01a25a90-f4fa-7d30-8356-c6dfa52adb14 (2026-12-09), effort 1, roster general, max-turns 80

## Results

Bumps five patch-level package pins in `Directory.Packages.props` to their latest versions:
Microsoft.CodeAnalysis.NetAnalyzers 11.0.100 → 11.0.101, TimeWarp.Build.Tasks 2.0.1-beta.2 →
2.0.1-beta.3, TimeWarp.SourceGenerators 1.0.0-beta.21 → 1.0.0-beta.22, TimeWarp.Builder
2.1.0-beta.1 → 2.1.0-beta.2, and TimeWarp.Flexbox 2.0.0-beta.3 → 2.0.0-beta.4. The new analyzer
and generator versions raise no new diagnostics, so no code changed and nothing is suppressed.
`ganda nuget outdated` now reports all packages up to date.

### How to validate

Smoke: `./bin/dev build`, then `ganda nuget outdated`.
Expect: build succeeds with 0 warnings and 0 errors; `ganda nuget outdated` prints
"All packages are up to date!"; every runfile under `tests/` exits 0. CI runs `./bin/dev test`
on the PR.

Gates run. This repo's `./bin/dev test` takes no file arguments: it runs every top-level
`tests/*.cs` runfile, one after another, with `dotnet run --file` (`tools/dev-cli/endpoints/test.cs`).
The 54 lines below are those same 54 runfiles, run one at a time in the same way, so together
they are the `./bin/dev test` result. All 54 pass. The implement pass ran the first 27 (layout,
table, panel and rule widgets); fix pass 1 (review round 1, M1) ran the other 27 after a fresh
`./bin/dev build`. `tests/cancel-key-press-01-basic.cs` has no `#if !JARIBU_MULTI` guard; it
still runs standalone and passes.

- `./bin/dev build` — succeeded, 0 warnings, 0 errors
- `dotnet run --file tests/layout-01-basic.cs` — pass (1)
- `dotnet run --file tests/layout-02-row-column.cs` — pass (2)
- `dotnet run --file tests/layout-03-grow.cs` — pass (1)
- `dotnet run --file tests/layout-04-wrap.cs` — pass (1)
- `dotnet run --file tests/layout-05-nesting.cs` — pass (1)
- `dotnet run --file tests/layout-06-emoji-ansi.cs` — pass (1)
- `dotnet run --file tests/layout-07-rounding.cs` — pass (3)
- `dotnet run --file tests/layout-08-min-width.cs` — pass (1)
- `dotnet run --file tests/layout-09-terminal-extensions.cs` — pass (4)
- `dotnet run --file tests/layout-10-widgets.cs` — pass (1)
- `dotnet run --file tests/table-widget-01-basic.cs` — pass (10)
- `dotnet run --file tests/table-widget-02-borders.cs` — pass (6)
- `dotnet run --file tests/table-widget-03-styling.cs` — pass (11)
- `dotnet run --file tests/table-widget-04-expand.cs` — pass (7)
- `dotnet run --file tests/table-widget-05-shrink.cs` — pass (16)
- `dotnet run --file tests/table-widget-06-emoji.cs` — pass (3)
- `dotnet run --file tests/table-widget-07-grow.cs` — pass (12)
- `dotnet run --file tests/table-widget-08-shrink-drop.cs` — pass (12)
- `dotnet run --file tests/table-widget-09-natural-width.cs` — pass (6)
- `dotnet run --file tests/table-widget-10-column-roles.cs` — pass (10)
- `dotnet run --file tests/table-widget-11-word-wrap.cs` — pass (9)
- `dotnet run --file tests/table-widget-12-max-lines.cs` — pass (7)
- `dotnet run --file tests/panel-widget-01-basic.cs` — pass (19)
- `dotnet run --file tests/panel-widget-02-terminal-extensions.cs` — pass (9)
- `dotnet run --file tests/panel-widget-03-word-wrap.cs` — pass (10)
- `dotnet run --file tests/rule-widget-01-basic.cs` — pass (10)
- `dotnet run --file tests/rule-widget-02-terminal-extensions.cs` — pass (9)
- `./bin/dev build` (fix pass 1) — succeeded, 0 errors
- `dotnet run --file tests/ansi-string-utils-01-basic.cs` — pass (21)
- `dotnet run --file tests/ansi-string-utils-02-wrap-text.cs` — pass (15)
- `dotnet run --file tests/ansi-string-utils-03-emoji-width.cs` — pass (7)
- `dotnet run --file tests/ansi-string-utils-04-split-lines.cs` — pass (6)
- `dotnet run --file tests/cancel-key-press-01-basic.cs` — pass ("All CancelKeyPress tests passed!")
- `dotnet run --file tests/console-encoding-01-basic.cs` — pass (22)
- `dotnet run --file tests/continuous-integration-build-01-gate.cs` — pass (5)
- `dotnet run --file tests/hyperlink-01-basic.cs` — pass (25)
- `dotnet run --file tests/plain-main-01-capture.cs` — pass (1)
- `dotnet run --file tests/rich-input-01-basic.cs` — pass (25)
- `dotnet run --file tests/stream-access-01-basic.cs` — pass (17)
- `dotnet run --file tests/stream-access-02-terminal.cs` — pass (19)
- `dotnet run --file tests/terminal-color-state-01-basic.cs` — pass (7)
- `dotnet run --file tests/terminal-control-utilities-01-basic.cs` — pass (13)
- `dotnet run --file tests/terminal-cursor-properties.cs` — pass (8)
- `dotnet run --file tests/terminal-static-01-basic.cs` — pass (10)
- `dotnet run --file tests/terminal-static-02-properties.cs` — pass (10)
- `dotnet run --file tests/terminal-static-03-operations.cs` — pass (7)
- `dotnet run --file tests/terminal-static-04-format.cs` — pass (18)
- `dotnet run --file tests/terminal-static-05-widgets.cs` — pass (16)
- `dotnet run --file tests/terminal-static-06-color.cs` — pass (14)
- `dotnet run --file tests/terminal-static-08-color.cs` — pass (13)
- `dotnet run --file tests/terminal-static-08-geometry.cs` — pass (13)
- `dotnet run --file tests/terminal-static-08-streams.cs` — pass (18)
- `dotnet run --file tests/terminal-window-buffer-geometry.cs` — pass (9)
- `dotnet run --file tests/test-terminal-context-01-integration.cs` — pass (12)
- `dotnet run --file tests/unicode-width-01-basic.cs` — pass (21)
- `./bin/dev deps check` — not available in this repo's dev CLI ("Unknown command")
- `ganda nuget outdated` — "All packages are up to date!" (15/15)

### Review

Round 1 (effort 1, roster general) found one bug (M1): the required `./bin/dev test` result was not in this record. Fix pass 1 ran the 27 unrecorded runfiles; all 54 now pass (see Gates run). Round 2 (effort 1, roster general) re-checked that record against `tools/dev-cli/endpoints/test.cs` and the 54 top-level `tests/*.cs` files. The set matches, with no missing file and no duplicate. The fix commit changes no product file. M1 stays fixed. No new findings. Disposition: clean. Final counts: 1 bug fixed, 0 open, 0 wontfix. Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/round-2/general.md`, `review/round-2/merged.md`, `review/disposition.md`.

## Review

- Round 1: M1 fixed in fix pass 1 (all 54 runfiles recorded)
- Round 2: Done
## Notes

`TimeWarp.Builder` and `TimeWarp.Flexbox` flow to consumers of the published packages.
The other three affect only this repo's build.

## Learnings

- Misread (review round 1): the Goal restatement's acceptance line said the tests that cover the consumers of Builder and Flexbox pass, and left the full `./bin/dev test` suite to CI. The task requirements say `./bin/dev build` and `./bin/dev test` pass. At that round, Results recorded 27 of 54 runfiles under `tests/`. The five pin bumps themselves are what the task asked for. The coverage gap was M1 in `review/round-1/merged.md`. Fix pass 1 rewrote the acceptance line to every runfile `./bin/dev test` runs and recorded all 54. The current restatement matches the task. Round 2 found no new mismatch.
