# Review framework

## Budget (by-diff)

- Lines changed: 95
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

# Review framework — task 055

**Date:** 2026-12-08
**Host task:** kanban/in-progress/055-bump-version-to-2-0-0-beta-7-for-release/
**Diff scope:** branch `task/055-bump-version-to-2-0-0-beta-7-for-release` vs `master` (merge base), tip 2570bd4; product diff is `source/Directory.Build.props` (1 line), the rest is the kanban move of `task.md`
**Plan / brief:** set `<Version>` from `2.0.0-beta.6` to `2.0.0-beta.7`; no other product change; no tag or publish
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** review oracle reviewer-claude (model claude-fable-5-2); session id not exposed to the reviewer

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
