# Round 1 — general
**Date:** 2026-12-09
**Scope reviewed:** branch `task/057-bump-version-to-2-0-0-beta-8-for-release` vs `master`, tip `b13c3cb` (bump commit `4b46852`)

## Summary

The change sets `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.7` to `2.0.0-beta.8`. That is the only product line in the diff. The other file is this task's `task.md`, moved from `to-do/` to `in-progress/` and filled in. Risk is low. No issues raised.

## What was checked

- `git diff master HEAD -- source/`: one line, `-<Version>2.0.0-beta.7</Version>` / `+<Version>2.0.0-beta.8</Version>` at `source/Directory.Build.props:28`. The suffix is `-beta.8`, not `+beta.8`, and the bump is a single step.
- That props file is the only `<Version>` under `source/`. No `<VersionPrefix>`, `<VersionSuffix>`, or csproj `<Version>` overrides the package version. `TimeWarp.Terminal` and `TimeWarp.Terminal.Layout` share it, which matches `documentation/developer/guides/releasing.md`.
- Other `2.0.0-beta.1` strings (`readme.md`, `documentation/dependents.md`, `documentation/release-notes/2.0.0-beta.1.md`, `samples/layout-dashboard.cs`, a comment in `tools/dev-cli/endpoints/workflow.cs`) name the first `net11.0` release. Earlier bumps left them alone. `TimeWarp.Flexbox` `2.0.0-beta.4` in `Directory.Packages.props` is a different package.
- The stated reason for the bump is on the branch. Task 056 (merge `b3a37c7`, PR #68) is in this history, and `Directory.Packages.props` pins `TimeWarp.Builder` `2.1.0-beta.2` and `TimeWarp.Flexbox` `2.0.0-beta.4`. This diff does not touch those pins.
- Tag `v2.0.0-beta.7` exists locally. No `v2.0.0-beta.8` tag exists, and none of the branch commits is tagged. The task forbids tagging and running `dev release`.
- Commits on the branch: `e292975` moves the task file (before the bump), `4b46852` is the version bump plus the kitchen fill-in, and `b13c3cb` is the host `chore(kanban): land task 057` commit, which adds only the implement-oracle session line. That land is not an implementer hand commit, and it does not change product code. The same host-land-after-bump shape was accepted on the beta.5 bump. `dev release` walks first-parent history back across kanban-only commits to the newest green run (`documentation/developer/guides/releasing.md`).
- The branch is one commit behind `master` (`41f3a8e`, `land kanban 057`). That commit renames the same task file into `in-progress/` and changes no lines and no product file. The two-dot product diff against master is still only the version line.
- Restatement against the task: `## Goal (implementer restatement)` keeps the version change, the kitchen boundary, no tag, and no `dev release`. It does not contradict the requirement that a hand commit must not leave the tip unattested. No misread.
- Recorded gates: `## Results` records `./bin/dev build` succeeded with 0 warnings and 0 errors and packed `TimeWarp.Terminal.2.0.0-beta.8.nupkg` and `TimeWarp.Terminal.Layout.2.0.0-beta.8.nupkg`. Tests were not run; the record says no test covers the version property and that CI runs the suite. The original checklist leaves `./bin/dev test` unchecked, which matches that record. `./bin/dev deps check` was not run because no package reference changed. `ganda repo audit` belongs to the host audit node; this task's checklist does not ask the implementer for it. `### How to validate` covers the version line and the build. The record is sufficient for a one-line version bump.

`ganda repo attest status` was considered for the post-bump land commit and was not run: the harness refused the command in this non-interactive session. The commit contents were read instead. No gate was run.

## Issues

None.
