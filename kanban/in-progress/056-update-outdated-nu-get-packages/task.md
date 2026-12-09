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

## Requirements

- Change only the five `PackageVersion` entries in `Directory.Packages.props`, plus whatever
  code a new analyzer or generator version requires to keep the build clean.
- Fix new analyzer warnings in code. Do not suppress them.
- `./bin/dev build` and `./bin/dev test` pass.
- `ganda nuget outdated` reports nothing outdated afterwards.

## Checklist

- [ ] Bump the five pins in `Directory.Packages.props`
- [ ] `./bin/dev build` is clean
- [ ] `./bin/dev test` passes
- [ ] `ganda nuget outdated` reports no outdated packages

## Session

- Created: c3fe3d02-9176-48b5-bdf1-5b1f9ef6b2d8 (2026-12-09)

## Notes

`TimeWarp.Builder` and `TimeWarp.Flexbox` flow to consumers of the published packages.
The other three affect only this repo's build.
