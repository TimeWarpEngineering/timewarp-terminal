# Bump version to 2.0.0-beta.6 for release

## Description

Master has two shipping changes since v2.0.0-beta.5: task 051 (tables render at natural
width when output is redirected, PR #63) and task 052 (`TableBuilder` column role presets,
`ColumnDrop`, and the `WindowWidth` below 1 fallback in `WriteTable`, PR #64).
Source and feed are both at 2.0.0-beta.5.

Set `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.5` to `2.0.0-beta.6`.
The prerelease suffix is `-beta.N`, never `+beta.N`. Bump once. The release is cut with
`dev release` from origin-home after this merges and master CI is green; this task does
not tag or publish.

## Requirements

- `source/Directory.Build.props` has `<Version>2.0.0-beta.6</Version>`.
- No other product change. Whatever `ganda repo audit --fix` changes is committed with it.
- No hand commits on the branch after the bump commit that leave the tip unattested.

## Goal (implementer restatement)

Raise the package version in `source/Directory.Build.props` from `2.0.0-beta.5` to
`2.0.0-beta.6` so tasks 051 and 052 can ship. Change nothing else in product code; no tag
or publish here.

Acceptance: `./bin/dev build` passes, and `./bin/dev check-version` reports source
`2.0.0-beta.6`, latest NuGet `2.0.0-beta.5`, and that the version is safe to release.

## Checklist

- [x] Set `<Version>` to `2.0.0-beta.6`
- [x] `./bin/dev build` passes
- [x] `./bin/dev check-version` shows the source version ahead of the feed
- [ ] `ganda repo audit` passes (host audit step)

## Acceptance criteria

- `./bin/dev check-version` reports source `2.0.0-beta.6`, latest NuGet `2.0.0-beta.5`, and that the version is safe to release.

## Review

- Round 1: Done

## Notes

- Task 052 already moved the whole repo, samples included, onto the `TimeWarp.SourceGenerators` 1.0.0-beta.21 analyzers. A new analyzer error here would be a new package bump from `ganda repo audit --fix`, not this task's edit.
- Follow-up consumer: `timewarp-ganda` task 795 adopts the 052 APIs once this version is on the feed.
- why: Steven 2026-12-05 "release 2.0.0-beta.6", after 052 merged

## Session

- Created: Claude Fable 5.2 (2026-12-05)
- Implemented: Claude Opus 5.5 (2026-12-05), ganda task work implement node
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session ffa3bfca-952f-4e39-9f53-f7429a5eeb19, max-turns 500, Done — 2026-12-05T11:37:13Z
- Review oracle: Grok 4.7, effort 1, roster general, turn cap 80; round 1 disposition clean — 2026-12-05
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, session id not exposed), max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-05
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session 77740805-d2bd-4ae6-a237-6bdf2486c173, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-05T11:40:32Z

## Results

Bumps the TimeWarp.Terminal and TimeWarp.Terminal.Layout package version from
`2.0.0-beta.5` to `2.0.0-beta.6` in `source/Directory.Build.props`, so the release can ship
task 051 (natural-width tables on redirected output, PR #63) and task 052 (`TableBuilder`
column role presets, `ColumnDrop`, and the `WindowWidth` fallback, PR #64). No other
product change. The release itself is cut with `dev release` from origin-home after merge.

### How to validate

- Smoke: `./bin/dev build` then `./bin/dev check-version`
- Expect: build succeeds; check-version prints source `2.0.0-beta.6`, latest NuGet
  `2.0.0-beta.5`, and "Version in source is new — safe to release."

Gates (2026-12-05):

- `./bin/dev build` — passed, 0 warnings, 0 errors
- `./bin/dev check-version` — source 2.0.0-beta.6, NuGet 2.0.0-beta.5, 1 prerelease increment ahead, safe to release
- Tests: none run; the change is a version property only and no test covers it. CI runs the full suite.
- `./bin/dev deps check` — not run; no package reference changed

### Review

- Rounds: 1. Effort 1, roster: general.
- Final counts: bug 0, suggestion 0, nit 0 (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**. No misread between the goal restatement and the task.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.
