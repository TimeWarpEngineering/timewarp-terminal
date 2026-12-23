## Goal (implementer restatement)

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

- Implementation under ganda task work on 2026-12-23.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-23T00:41:31Z

## Results

Updated all nine development pins in Directory.Packages.props. CodeStyle 5.13.0 requires Roslyn 5.13, while SDK 11.0.101 supplies Roslyn 5.12. Both CodeStyle assemblies failed to load. The task requires keeping the product at 2.0.0-beta.10, so the audit's automatic change to beta.11 was undone. The walk needs a compatible compiler or a revised CodeStyle target and an audit that preserves the dev-only version.

### How to validate

- Smoke with `./bin/dev build`. Expect a clean build. Failed with two CS9057 errors in timewarp-terminal.
- `ganda repo fix CS9057 --dry-run` found no code fix and proposed zero file changes.
- No production source or test files changed, so no targeted tests applied.
- Run `ganda repo audit --fix`. Expect a clean audit and unchanged product version. 43 checks passed and verify-build failed. The audit raised the product version as described above.

## Blocked

2026-12-23: Provide a compatible Roslyn 5.13 SDK or revise the CodeStyle target to 5.12.0, and resolve the audit’s automatic product version bump for this dev-only refresh.
