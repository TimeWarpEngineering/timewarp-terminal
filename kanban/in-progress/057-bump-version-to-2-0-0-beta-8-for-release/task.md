# Bump version to 2.0.0-beta.8 for release

## Description

`v2.0.0-beta.7` is tagged and published. Task 056 (PR #68) has since bumped the
`TimeWarp.Builder` and `TimeWarp.Flexbox` dependencies, which flow to package consumers.
Bump the version so `dev release` can cut `v2.0.0-beta.8`.

## Requirements

- Change `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.7` to `2.0.0-beta.8`.
- Change nothing else outside this task's kitchen.
- Make no hand commits on the branch after the bump commit: an unattested branch tip
  fails the release job's attestation gate.
- Do not tag or run `dev release`. The release is cut from master after this merges.

## Goal (implementer restatement)

Prepare the next prerelease: set the package version to `2.0.0-beta.8` so `dev release` can cut
`v2.0.0-beta.8` from master after this merges, shipping the dependency bumps from task 056.

Acceptance criteria:
- `source/Directory.Build.props` has `<Version>2.0.0-beta.8</Version>`.
- No other change outside this task's kitchen; no tag and no `dev release` run.
- `./bin/dev build` is clean; the full `./bin/dev test` runs in CI on the PR.

## Checklist

- [x] `<Version>` is `2.0.0-beta.8` in `source/Directory.Build.props`
- [x] `./bin/dev build` is clean
- [ ] `./bin/dev test` passes (CI runs the full suite on the PR)

## Session

- Created: c3fe3d02-9176-48b5-bdf1-5b1f9ef6b2d8 (2026-12-09)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session e51ab725-fb5b-4d1d-ad00-a5cdd33e1d7f, max-turns 500, Done — 2026-12-09T13:23:10Z

## Notes

Same shape as task 055 (the beta.7 bump).

## Results

Bumps `<Version>` in `source/Directory.Build.props` from `2.0.0-beta.7` to `2.0.0-beta.8` so the
`TimeWarp.Builder` and `TimeWarp.Flexbox` dependency bumps from task 056 (PR #68) can ship as
`v2.0.0-beta.8`. No other source change. The release is cut from master with `dev release` after
this merges.

Gates:
- `./bin/dev build`: succeeded, 0 warnings, 0 errors; packed `TimeWarp.Terminal.2.0.0-beta.8.nupkg` and `TimeWarp.Terminal.Layout.2.0.0-beta.8.nupkg`.
- Tests: no test file added or edited, and no test covers the version property; the full `./bin/dev test` runs in CI on the PR.
- `./bin/dev deps check`: not run; no package reference changed.

### How to validate

Smoke: `./bin/dev build`
Expect: build succeeds with 0 warnings and `artifacts/packages/` contains `TimeWarp.Terminal.2.0.0-beta.8.nupkg` and `TimeWarp.Terminal.Layout.2.0.0-beta.8.nupkg`.

Smoke: `grep '<Version>' source/Directory.Build.props`
Expect: `<Version>2.0.0-beta.8</Version>`.
