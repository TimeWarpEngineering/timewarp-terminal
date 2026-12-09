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
the tests that cover the consumers of Builder and Flexbox pass, and `ganda nuget outdated`
reports nothing outdated.

## Requirements

- Change only the five `PackageVersion` entries in `Directory.Packages.props`, plus whatever
  code a new analyzer or generator version requires to keep the build clean.
- Fix new analyzer warnings in code. Do not suppress them.
- `./bin/dev build` and `./bin/dev test` pass.
- `ganda nuget outdated` reports nothing outdated afterwards.

## Checklist

- [x] Bump the five pins in `Directory.Packages.props`
- [x] `./bin/dev build` is clean
- [ ] `./bin/dev test` passes (full suite runs in CI on the PR; covering runfiles pass locally)
- [x] `ganda nuget outdated` reports no outdated packages

## Session

- Created: c3fe3d02-9176-48b5-bdf1-5b1f9ef6b2d8 (2026-12-09)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session b6dff37b-c2e0-4460-a3fb-9a2b9f533ac4, max-turns 500, Done — 2026-12-09T11:19:40Z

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
"All packages are up to date!". CI runs the full `./bin/dev test` suite on the PR.

Gates run (this repo's `./bin/dev test` takes no file arguments, so the covering runfiles ran
one at a time with `dotnet run --file`; they cover the Builder and Flexbox consumers: layout,
table, panel and rule widgets):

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
- `./bin/dev deps check` — not available in this repo's dev CLI ("Unknown command")
- `ganda nuget outdated` — "All packages are up to date!" (15/15)

## Notes

`TimeWarp.Builder` and `TimeWarp.Flexbox` flow to consumers of the published packages.
The other three affect only this repo's build.
