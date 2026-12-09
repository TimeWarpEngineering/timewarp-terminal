# Review framework

## Budget (by-diff)

- Lines changed: 91
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

# Review framework — task 057

**Date:** 2026-12-09
**Host task:** kanban/in-progress/057-bump-version-to-2-0-0-beta-8-for-release/
**Diff scope:** branch `task/057-bump-version-to-2-0-0-beta-8-for-release` vs `master` (three-dot from merge-base `ce94899`, and two-dot against master tip `41f3a8e`). Branch tip `b13c3cb`. Product diff is `source/Directory.Build.props` (1 line). The rest is the kanban move and edits of `task.md`. The branch is 3 ahead and 1 behind; the commit behind is `41f3a8e` (`land kanban 057`), a rename of the task file into `in-progress/` with no content change.
**Plan / brief:** set `<Version>` from `2.0.0-beta.7` to `2.0.0-beta.8` so `dev release` can cut that prerelease after merge; no other change outside this kitchen; no hand commit that leaves the tip unattested; no tag and no `dev release`.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle, Grok 4.7, session `01a25af8-edfc-74c3-a192-cd9a7d991f25`

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading
  the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to
  the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the
  command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`
