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

Resume existing parked 063 after verified ceiling 064 merge in PR 74.
Merge latest master into the claimed task branch without rebasing.
Restore Microsoft.CodeAnalysis.CSharp.CodeStyle to 5.12.0 explicitly; sdk-roslyn protects future scans but does not undo a stale plan.
Keep the other compatible updates from 063, including independently versioned NetAnalyzers when eligible.
Preserve all ganda repo audit --fix changes and its version policy; do not add a discretionary version bump or release.
Verify fresh scoped dry run, build, tests and audit, document results, then follow regular review, CI and merge gates.
Do not launch a duplicate walk.

## Session

- Implementation under ganda task work on 2026-12-23.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Blocked — 2026-12-23T00:41:31Z
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-23T01:10:06Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session ea5af225-2309-415c-be91-ed5c17c32678, max-turns 80, artifacts verdict.json, disposition.md — 2026-12-23T01:11:17Z

## Previous attempt

Updated all nine development pins in Directory.Packages.props. CodeStyle 5.13.0 requires Roslyn 5.13, while SDK 11.0.101 supplies Roslyn 5.12. Both CodeStyle assemblies failed to load. The task requires keeping the product at 2.0.0-beta.10, so the audit's automatic change to beta.11 was undone. The walk needs a compatible compiler or a revised CodeStyle target and an audit that preserves the dev-only version.

### Previous gates

- Smoke with `./bin/dev build`. Expect a clean build. Failed with two CS9057 errors in timewarp-terminal.
- `ganda repo fix CS9057 --dry-run` found no code fix and proposed zero file changes.
- No production source or test files changed, so no targeted tests applied.
- Run `ganda repo audit --fix`. Expect a clean audit and unchanged product version. 43 checks passed and verify-build failed. The audit raised the product version as described above.

## Blocked

2026-12-23: Provide a compatible Roslyn 5.13 SDK or revise the CodeStyle target to 5.12.0, and resolve the audit’s automatic product version bump for this dev-only refresh.

## Session

Resumed after PR #74. Integrated origin/master deeead0 and retained the task branch resume note. The base already carries version 2.0.0-beta.11.

## Results

Updated eight development dependencies across Amuru, Jaribu, Nuru and Roslynator. Restored CodeStyle to 5.12.0 to match the compiler in SDK 11.0.101 and resolve CS9057. NetAnalyzers remains current at 11.0.101. The product version stays at 2.0.0-beta.11 from master. No release was made.

### How to validate

Smoke both projects with the commands below. Expect the scanner to defer CodeStyle 5.13.0, both assemblies to build without analyzer diagnostics, and all smoke tests and audit checks to pass. The dev test command has no files parameter, so the standalone tests ran sequentially.

- `ganda nuget outdated --package 'Microsoft.CodeAnalysis.*' --dry-run --no-cache` selected CodeStyle 5.12.0, deferred 5.13.0 and reported NetAnalyzers current.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/terminal-static-01-basic.cs` passed 10/10.
- `dotnet run --file tests/layout-07-rounding.cs` passed 3/3.
- `ganda repo audit --fix` passed all 43 checks with zero warnings.

### Review disposition

- Round 1, effort 1, roster `general`, reviewed at 5d0919e.
- Final counts: 0 open, 0 fixed, 1 wontfix (nit M1).
- Outcome: accepted-exceptions. M1: the pin comment in `Directory.Packages.props` still names the Nuru beta.26 and Amuru beta.15 floor; the pins themselves are correct. Update it with the next Nuru bump.
- Paths: `review/review-framework.md`, `review/round-1/merged.md`, `review/disposition.md`.

## Review

- Round 1: Done
