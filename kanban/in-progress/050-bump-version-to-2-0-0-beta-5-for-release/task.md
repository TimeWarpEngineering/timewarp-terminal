# Bump version to 2.0.0-beta.5 for release

## Description

Master has one shipping change since v2.0.0-beta.4: task 049 (table column widths from a
TimeWarp.Flexbox row, plus `TableColumn.Shrink` and `TableColumn.DropPriority`, PR #61).
Source and feed are both at 2.0.0-beta.4.

Set `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.4` to `2.0.0-beta.5`.
The prerelease suffix is `-beta.N`, never `+beta.N`. Bump once. The release is cut with
`dev release` from origin-home after this merges and master CI is green; this task does
not tag or publish.

## Requirements

- `source/Directory.Build.props` has `<Version>2.0.0-beta.5</Version>`.
- No other product change. Whatever `ganda repo audit --fix` changes is committed with it.
- No hand commits on the branch after the bump commit that leave the tip unattested.

## Checklist

- [x] Set `<Version>` to `2.0.0-beta.5`
- [x] `./bin/dev build` passes
- [x] `./bin/dev check-version` shows the source version ahead of the feed
- [x] `ganda repo audit` passes

## Acceptance criteria

- `./bin/dev check-version` reports source `2.0.0-beta.5`, latest NuGet `2.0.0-beta.4`, and that the version is safe to release.

## Review

- Round 1: Done

## Notes

- Core `TimeWarp.Terminal` now depends on `TimeWarp.Flexbox`; confirm the packed nuspec lists it.
- why: Steven 2026-12-03 "release and then file follow up in ganda", after 049 merged

## Goal (implementer restatement)

Master already contains the one change that should ship in the next prerelease: table column widths from a TimeWarp.Flexbox row, plus `TableColumn.Shrink` and `TableColumn.DropPriority` (task 049, PR #61). The source version and the NuGet feed are both still `2.0.0-beta.4`, so a release cannot be cut until the source version moves ahead of the feed.

This task changes `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.4` to `2.0.0-beta.5`, with a hyphen in the prerelease suffix. That is the only product edit, plus anything `ganda repo audit --fix` writes if the audit needs a fix. The bump commit is the branch tip, so the commit hook attests the tree the release will ship. Tagging and publishing stay outside this task; they happen later with `dev release` from a clean origin-home master after this merges and master CI is green. The packed `TimeWarp.Terminal` nuspec must list the `TimeWarp.Flexbox` dependency that core now takes.

Acceptance: `./bin/dev check-version` reports source `2.0.0-beta.5`, latest NuGet `2.0.0-beta.4`, and that the version is safe to release.

## Session

- Implementer: Grok 4.7 (2026-12-03)
- `origin/master` (`22cb0ac`, land kanban 050) and this branch's parent have the same tree. Joined that history before the bump so the bump commit is the tip. The merge only joins history.
- The packed `TimeWarp.Terminal` nuspec lists `TimeWarp.Flexbox` `2.0.0-beta.3`. `TimeWarp.Terminal.Layout` lists the same dependency. No product change followed from that check.
- `ganda repo audit` first reported one advisory warning: `vscode-window-icon`, because `.vscode/settings.json` is missing. `ganda repo audit --fix` wrote that file. `.gitignore` ignores `.vscode/*`, so the file stays untracked, same as task 048. The post-fix audit passed with 0 warnings. A clean checkout still has the advisory warning.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-03T11:22:09Z
- Review oracle: Claude Opus 5.5 (claude-opus-5-5), effort 1, roster general, turn cap 80; round 1 disposition clean — 2026-12-03
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 7df72cf6-89f0-479a-a7df-2fae95fbd2da, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-03T11:23:10Z

## Results

`source/Directory.Build.props` `<Version>` is `2.0.0-beta.5` (one bump, hyphen suffix). No other product file changed. Release build packed `TimeWarp.Terminal.2.0.0-beta.5` and `TimeWarp.Terminal.Layout.2.0.0-beta.5`. The `TimeWarp.Terminal` nuspec depends on `TimeWarp.Flexbox` `2.0.0-beta.3`. `./bin/dev check-version` reports source `2.0.0-beta.5`, latest NuGet `2.0.0-beta.4`, and that the version is safe to release. This task does not tag or publish.

### How to validate

**Smoke**

```bash
rg '<Version>' source/Directory.Build.props
./bin/dev check-version
unzip -p artifacts/packages/TimeWarp.Terminal.2.0.0-beta.5.nupkg TimeWarp.Terminal.nuspec
```

**Expect:** the Version element is `2.0.0-beta.5`. `check-version` prints source `2.0.0-beta.5`, latest NuGet `2.0.0-beta.4`, packages `TimeWarp.Terminal` and `TimeWarp.Terminal.Layout`, and `Version in source is new — safe to release.` The core nuspec lists `TimeWarp.Flexbox` version `2.0.0-beta.3`.

**Automated gate**

- `./bin/dev build`: passed (0 warnings, 0 errors). Packed `TimeWarp.Terminal.2.0.0-beta.5` and `TimeWarp.Terminal.Layout.2.0.0-beta.5`.
- No test file: the change is the Version property only, so no Jaribu runfile was run. CI runs `./bin/dev test`.
- `./bin/dev check-version`: passed. Source `2.0.0-beta.5`, latest NuGet `2.0.0-beta.4`, one prerelease increment ahead, safe to release.
- `ganda repo audit`: exit 0 (41 passed, 0 failed, 1 warning: `vscode-window-icon`, `.vscode/settings.json` missing). `ganda repo audit --fix` wrote that gitignored file and did not change a tracked file. The audit then exited 0 with 42 passed, 0 failed, 0 warnings while the untracked file is on disk. A clean checkout still has the advisory warning.

**Not in scope:** tagging and NuGet publish. `dev release` runs from a clean origin-home master after this merges and master CI is green.

### Review

- Rounds: 1. Effort 1, roster: general.
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
