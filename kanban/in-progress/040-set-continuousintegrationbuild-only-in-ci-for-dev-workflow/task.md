# Set ContinuousIntegrationBuild only in CI for dev workflow

## Description

`dev workflow` currently sets `ContinuousIntegrationBuild=true` on the Release build wherever it runs, including a developer or agent machine.

Call site: `tools/dev-cli/endpoints/workflow.cs:134`, in `RunPrWorkflowAsync` step 2 (`DotNet.Build(...).WithConfiguration("Release").WithProperty("ContinuousIntegrationBuild", "true")`).

Use the same gate as Mediator's `Directory.Build.props:8-9`: `<ContinuousIntegrationBuild Condition="'$(GITHUB_ACTIONS)' == 'true'">true</ContinuousIntegrationBuild>` (or an equivalent `CI` env gate). The property should be true in GitHub Actions / CI packaging, and unset or false for a local `dev workflow` / `dev build`.

## Requirements

- Local `dev workflow` must not force `ContinuousIntegrationBuild=true`. `dev build` already does not set it (checked 2026-12-03: the `workflow.cs` call site is the only one in the repo); keep it that way.
- CI packs and official workflow runs still set it (GITHUB_ACTIONS or CI).
- Prefer setting the property in MSBuild props with a condition, rather than a hard-coded `-p:` on every local invocation, if that keeps CI behavior.

## Checklist

- [x] Remove or gate the unconditional `.WithProperty("ContinuousIntegrationBuild", "true")` at `workflow.cs:134`
- [x] Confirm CI / release packaging still sets `ContinuousIntegrationBuild`
- [x] Confirm a local `dev workflow` build runs with `ContinuousIntegrationBuild` unset or false

## Acceptance criteria

- A local `dev workflow` build (no `GITHUB_ACTIONS` / `CI`) does not pass or set `ContinuousIntegrationBuild=true`. `dev workflow` runs `dotnet clean` as step 1, so a no-change rerun of the whole workflow is not incremental and is not the test.
- CI-produced packages still get `ContinuousIntegrationBuild` (deterministic / SourceLink-style CI semantics).

## Goal (implementer restatement)

`dev workflow` passes `ContinuousIntegrationBuild=true` on every Release solution build, including a developer or agent machine. The flag belongs to CI packaging, not to the local command.

This is done when:

- The workflow command no longer passes the property.
- A Release build of the packable projects sets `ContinuousIntegrationBuild` when `GITHUB_ACTIONS` or `CI` is `true`.
- A Release build with neither variable set leaves the property unset or false. That is the local `dev workflow` and `dev build` case.
- A Debug build leaves the property unset, so the workflow's later sample and test steps do not pick up CI path mapping.

## Review

- Round 1: Done

## Notes

- The 2026-11-12 audit also saw **52 `dotnet build-server shutdown` spans in 7 days** on SigNoz service `dotnet-cli`. That call is **not** in this repo. The hunt lives on timewarp-jenzi 011. One known in-tree caller elsewhere is a Jaribu test helper (`timewarp-jaribu` `testing-platform-props.transitive-consumer.cs:203`), which is unlikely to explain the 52.
- Sibling: timewarp-flexbox 157 (same pack flag at `workflow-command.cs:155`).
- Filed by Jenzi from cross-repo build-telemetry audit 2026-11-12.
- Groomed 2026-12-03: call site updated from `workflow.cs:124` (`-p:` form) to `workflow.cs:134` (`.WithProperty` form); the incremental-rerun acceptance was replaced because the workflow cleans first.

## Session

- Implementation: ganda task work 040 (2026-12-03)
- The commit-hook attest failed `package-pin-currency` (Amuru and Tools beta.11, Jaribu beta.18, Nuru and Nuru.DevCli beta.18) and `runfile-executable` (the new test shebang). `ganda repo audit --fix` raised those pins and set the executable bit. The Amuru comment in `Directory.Packages.props` now names beta.12.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-03T01:03:08Z
- Review oracle: claude (model claude-opus-5-5), session id not exposed in print mode, effort 2, roster general, turn cap 120 — round 1 clean, 2026-12-03
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 330bb7d5-0b04-4c3d-a870-116b7c905e50, max-turns 120, artifacts general.md, merged.md, disposition.md — 2026-12-03T01:04:46Z

## Results

`dev workflow` no longer passes `ContinuousIntegrationBuild`. `source/Directory.Build.props` sets it on Release builds of the packable projects when `GITHUB_ACTIONS` or `CI` is `true`. Debug stays unset, so the workflow sample and test steps do not take CI path maps. A full `dev workflow` was not run: step 4 is the whole suite, and step 1 cleans.

### How to validate

Smoke: `CI=true GITHUB_ACTIONS=true dotnet run --file tests/continuous-integration-build-01-gate.cs`

Expect: 5 passed. Release with both variables `false` evaluates to unset or `false` on both packable projects. Release with either variable `true` evaluates to `true`. Debug with both `true` stays unset or `false`. `tools/dev-cli/endpoints/workflow.cs` contains neither `WithProperty("ContinuousIntegrationBuild"` nor `-p:ContinuousIntegrationBuild`.

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` → exit 0 (again after the pin bump)
- `./bin/dev build` → exit 0, 0 Warning(s), 0 Error(s) (again after the pin bump)
- `CI=true GITHUB_ACTIONS=true dotnet run --file tests/continuous-integration-build-01-gate.cs` → exit 0, 5 passed (again after the pin bump)
- `ganda repo audit --fix` → exit 0, 42 passed, 0 failed, 0 warnings

### Review disposition

- Rounds: 1. Effort 2, roster: general.
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**. No findings. The reviewer ran no gates and relied on the record above.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
