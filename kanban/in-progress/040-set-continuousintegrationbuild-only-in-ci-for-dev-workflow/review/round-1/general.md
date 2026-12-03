# Round 1 — general
**Date:** 2026-12-03
**Scope reviewed:** branch `task/040-set-continuousintegrationbuild-only-in-ci-for-dev` vs `master`: `tools/dev-cli/endpoints/workflow.cs`, `source/Directory.Build.props`, `tests/continuous-integration-build-01-gate.cs`, `documentation/developer/guides/releasing.md`, `Directory.Packages.props` (audit --fix pin bumps), kanban move.

## Summary

The change removes `.WithProperty("ContinuousIntegrationBuild", "true")` from the `dev workflow` Release build and sets the property in `source/Directory.Build.props` only when `Configuration == Release` and `GITHUB_ACTIONS` or `CI` is `true`. Risk is low. The new runfile test evaluates the property with `dotnet msbuild -getProperty` for both packable projects across local, GitHub Actions, CI, and Debug cases, and checks that `workflow.cs` no longer passes it. No issues found.

## Checks made

- **Scope parity with the old global property.** The removed `-p:` applied to every project in `timewarp-terminal.slnx`. The solution holds only `source/timewarp-terminal` and `source/timewarp-terminal-layout`, both under `source/`, so a props file in `source/` covers the same set. No other packable project exists: the root, `tests/`, `samples/`, and `tools/dev-cli/` props all set `IsPackable=false`.
- **CI still packs with the property.** `.github/workflows/workflow.yml` runs `dev workflow` on GitHub-hosted runners, which set `GITHUB_ACTIONS=true` and `CI=true`. `dev workflow --mode release` publishes the artifact from the green CI run and does not rebuild (`workflow.release.cs` has no `DotNet.Build`/`Pack`), so the published nupkgs come from the gated Release build.
- **Local build.** `dev build` (`build.cs:37`) never passed the property, and still does not. With neither variable set, the props leave it unset.
- **`$(Configuration)` at props time.** Both callers pass `-c Release` as a global property, so the condition sees it. This is the same pattern the file already uses for `GeneratePackageOnBuild`.
- **Test discovery.** `dev test` (`test.cs:140`) runs every `tests/*.cs` file one at a time with `dotnet run --file`, so the new file is picked up. The shebang and the `#:project` header match the other tests. The test passes explicit `GITHUB_ACTIONS`/`CI` values to each child `msbuild`, so it gives the same result locally and under GitHub Actions.
- **Recorded gates.** `## Results` / `### How to validate` record self-install, `./bin/dev build`, the new test (5 passed), and `ganda repo audit --fix` (42 passed), all rerun after the pin bump. A full `dev workflow` was not run, and the record says why (step 1 cleans and step 4 is the whole suite). The new test covers the change directly, so the record is sufficient.
- **Pin bumps.** The `Directory.Packages.props` changes come from `ganda repo audit --fix`, which is policy. The Amuru comment was updated to match.
- **Goal restatement vs task.** The restatement matches the task's requirements and acceptance criteria. It adds a Debug-unset clause, which is consistent with the task and tested. No misread.

## Issues

<!-- None. -->
