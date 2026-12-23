# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-terminal

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-terminal.
Filter: (all)
Outdated:
  TimeWarp.Amuru 3.0.0-beta.15 -> 3.0.0-beta.17 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru.Tools 3.0.0-beta.15 -> 3.0.0-beta.17 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Jaribu 1.0.0-beta.23 -> 1.0.0-beta.25 (dev-only: tests/Directory.Build.props)
  TimeWarp.Nuru 4.0.0-beta.26 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Nuru.DevCli 4.0.0-beta.26 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
  Roslynator.Analyzers 5.0.1 -> 5.1.0 (dev-only: PrivateAssets=all on Directory.Build.props)
  Roslynator.CodeAnalysis.Analyzers 5.0.1 -> 5.1.0 (dev-only: PrivateAssets=all on Directory.Build.props)
  Roslynator.Formatting.Analyzers 5.0.1 -> 5.1.0 (dev-only: PrivateAssets=all on Directory.Build.props)
  Microsoft.CodeAnalysis.CSharp.CodeStyle 5.12.0 -> 5.13.0 (dev-only: PrivateAssets=all on Directory.Build.props)
Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
Edit Directory.Packages.props in this repo only.

## Session

- Minted by ganda task wave run 20261223T000515Z-1aec6b
- Wave plan: dev-only, no release
