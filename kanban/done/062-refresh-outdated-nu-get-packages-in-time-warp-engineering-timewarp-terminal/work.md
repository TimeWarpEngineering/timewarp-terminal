# Work: task 062

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-terminal (filter TimeWarp*).
- TimeWarp.Builder 2.1.0-beta.2 -> 2.1.0-beta.3.
- TimeWarp.Flexbox 2.0.0-beta.4 -> 2.0.0-beta.5.
- TimeWarp.Build.Tasks 2.0.1-beta.3 -> 2.0.1-beta.4 (dev-only pin, bumped in this same task).
- TimeWarp.SourceGenerators 1.0.0-beta.22 -> 1.0.0-beta.23 (dev-only pin, bumped in this same task).
- After the bump, build; commit the bump; for each new diagnostic id run `ganda repo fix <ID> --dry-run`, apply shipped code fixes with `ganda repo fix <ID>`, hand-fix the rest (never TWA0053 via the fixer).
- Edit Directory.Packages.props in this repo only.
- Set <Version> in source/Directory.Build.props from 2.0.0-beta.9 to 2.0.0-beta.10.

## Results

This bumps the TimeWarp packages in `Directory.Packages.props`. TimeWarp.Builder goes to 2.1.0-beta.3, TimeWarp.Flexbox to 2.0.0-beta.5, TimeWarp.Build.Tasks to 2.0.1-beta.4 and TimeWarp.SourceGenerators to 1.0.0-beta.23. It also sets `<Version>` in `source/Directory.Build.props` to 2.0.0-beta.10. SourceGenerators beta.23 now applies TWA0023 (identifier must end with its type stem) to lambda and local-function parameters, which produced 97 new errors. Two were in `source/timewarp-terminal-layout/layout-canvas.cs` and 95 were in runfiles under `tests/`, `samples/` and `tools/dev-cli/`. `ganda repo fix TWA0023 --dry-run` reports no code fix in the analyzer packages, so every site was renamed by hand to its type stem. For example `i => i.Grow(1)` became `flexItemBuilder => flexItemBuilder.Grow(1)`, `t`/`table` became `tableBuilder`, and `args` became `consoleCancelEventArgs`. A nested builder gets a prefix (`rowLayoutBuilder`). No behavior changes.

### How to validate

Smoke: `./bin/dev build`, then `dotnet run --file tests/layout-03-grow.cs` and `dotnet run --file samples/layout-dashboard.cs`.
Expect: the build passes with 0 warnings and 0 errors, the test reports Passed, and the sample renders its dashboard with no TWA0023 diagnostics.

Gates run on the committed tree:

- `./bin/dev build`: passed, 0 warnings, 0 errors.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` (dev-cli edited): succeeded.
- `dotnet build samples/<each>.cs` (6 samples, compile check): all exit 0.
- `./bin/dev test` has no `files` parameter, so each edited test file was run with `dotnet run --file`, one after another:
  - `tests/cancel-key-press-01-basic.cs`: passed ("All CancelKeyPress tests passed!"). This file has no `#if !JARIBU_MULTI` guard; CI runs it too.
  - `tests/layout-03-grow.cs`: passed 1.
  - `tests/layout-04-wrap.cs`: passed 1.
  - `tests/layout-05-nesting.cs`: passed 1.
  - `tests/layout-06-emoji-ansi.cs`: passed 1.
  - `tests/layout-07-rounding.cs`: passed 3.
  - `tests/layout-08-min-width.cs`: passed 1.
  - `tests/layout-09-terminal-extensions.cs`: passed 4.
  - `tests/layout-10-widgets.cs`: passed 1.
  - `tests/panel-widget-02-terminal-extensions.cs`: passed 9.
  - `tests/rule-widget-02-terminal-extensions.cs`: passed 9.
  - `tests/table-widget-03-styling.cs`: passed 11.
  - `tests/terminal-static-05-widgets.cs`: passed 16.
  - `tests/terminal-static-06-color.cs`: passed 14.
  - The `LayoutCanvas` code is also covered by `tests/layout-01-basic.cs` (passed 1) and `tests/layout-02-row-column.cs` (passed 2).
- `ganda repo fix TWA0023 --dry-run --path source/timewarp-terminal-layout`: "no code fix in the project's analyzer packages; 2 remain". This is why the sites were fixed by hand.
- `ganda repo audit --fix`: pass, 44 passed, 0 failed, 0 warnings. It changed no files.

### Review disposition

Round 1 (2026-12-22). Roster: general. Effort: 2 (host by-diff budget). Reviewed `62f1b1e86d735c22b54a699ca75e2b1ecaffb48b` against the task and the goal restatement. The restatement matches the task; no misread.

The diff bumps TimeWarp.Builder to 2.1.0-beta.3, TimeWarp.Flexbox to 2.0.0-beta.5, TimeWarp.Build.Tasks to 2.0.1-beta.4, and TimeWarp.SourceGenerators to 1.0.0-beta.23 in this repo's `Directory.Packages.props`, sets `<Version>` to `2.0.0-beta.10`, and renames lambda and local-function parameters to type stems after TWA0023. Those renames keep the type name at the end of the identifier and do not change call behavior. Dev-only pins still have `PrivateAssets=all` in `Directory.Build.props`. The recorded build, six-sample compile, edited runfile runs, dev-cli self-install, TWA0023 dry-run, and audit cover the change. Review did not re-run those gates.

Counts: bug 0 open / 0 fixed / 0 wontfix; suggestion 0; nit 0. Final open count: 0. Disposition: clean. No wontfix and no escalation. Host renders `review/round-1/` from the review answer. Framework: `review/review-framework.md`.

## Review

- Round 1: Done

## Notes

- `./bin/dev build` compiles only `source/` projects. The runfile sites showed up only when each file under `tests/`, `samples/` and `tools/dev-cli/dev.cs` was compiled with `dotnet build <file>.cs`.
- An unscoped `ganda repo fix TWA0023 --dry-run` ran for more than 10 minutes and was stopped. It left `tests/terminal-static-08-streams.cs.ganda-code-fix.csproj` behind, and that file was deleted (it was never committed). Scoping the run with `--path` returned at once.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 6e5b8d2a-8c75-461a-bcb8-a4feaa01579f, max-turns 500, Done — 2026-12-21T18:56:39Z
- Review oracle: general axis (grok, effort 2), round 1, clean, head 62f1b1e86d735c22b54a699ca75e2b1ecaffb48b (2026-12-22)
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a299f6-e6a1-7813-88c9-8cc652d13333, max-turns 120, artifacts verdict.json — 2026-12-21T19:00:48Z
