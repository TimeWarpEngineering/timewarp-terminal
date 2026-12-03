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

- [ ] Remove or gate the unconditional `.WithProperty("ContinuousIntegrationBuild", "true")` at `workflow.cs:134`
- [ ] Confirm CI / release packaging still sets `ContinuousIntegrationBuild`
- [ ] Confirm a local `dev workflow` build runs with `ContinuousIntegrationBuild` unset or false

## Acceptance criteria

- A local `dev workflow` build (no `GITHUB_ACTIONS` / `CI`) does not pass or set `ContinuousIntegrationBuild=true`. `dev workflow` runs `dotnet clean` as step 1, so a no-change rerun of the whole workflow is not incremental and is not the test.
- CI-produced packages still get `ContinuousIntegrationBuild` (deterministic / SourceLink-style CI semantics).

## Notes

- The 2026-11-12 audit also saw **52 `dotnet build-server shutdown` spans in 7 days** on SigNoz service `dotnet-cli`. That call is **not** in this repo. The hunt lives on timewarp-jenzi 011. One known in-tree caller elsewhere is a Jaribu test helper (`timewarp-jaribu` `testing-platform-props.transitive-consumer.cs:203`), which is unlikely to explain the 52.
- Sibling: timewarp-flexbox 157 (same pack flag at `workflow-command.cs:155`).
- Filed by Jenzi from cross-repo build-telemetry audit 2026-11-12.
- Groomed 2026-12-03: call site updated from `workflow.cs:124` (`-p:` form) to `workflow.cs:134` (`.WithProperty` form); the incremental-rerun acceptance was replaced because the workflow cleans first.
