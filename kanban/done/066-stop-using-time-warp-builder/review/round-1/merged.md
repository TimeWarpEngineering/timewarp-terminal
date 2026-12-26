# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 4d40e81f251fda39708a6665e9996b9da0f6223f..c86fb9ba82b0f6176c1a9b6bb447ea0a62d2a89f
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 1 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: Directory.Packages.props:14

Opportunity. The recorded validation does not cover the tree this branch ships. Trigger (produced): work.md says the audit updated central package versions after the test run. That raised Jaribu beta.25 to beta.27, Nuru and Nuru.DevCli beta.28 to beta.31, Amuru and Amuru.Tools beta.17 to beta.18, and Build.Tasks beta.4 to beta.5. Directory.Packages.props was written at 00:52:52, while the Layout project.assets.json still dates from 00:46:51, so Layout was not restored on the new pins. The recorded run also covers 28 of the 54 test files, although the checklist item 'Build and run the tests and the samples' is ticked. Impact: nothing on record shows that the tests pass on the shipped test framework version or that Layout builds with the shipped Build.Tasks. Fix: on the final pins, run ./bin/dev build, the full ./bin/dev test and the samples, then replace the stale lines under How to validate with those results. Keep the pin bumps; they are audit policy. Recurrence: run the audit fix before the final build and test.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: documentation/dependents.md:16

Opportunity, documentation drift. The change deleted the timewarp-builder row from Known Dependents. That row records a repo that consumes TimeWarp.Terminal, not a dependency on the TimeWarp.Builder package. Trigger (produced): timewarp-builder master still references TimeWarp.Terminal in tools/dev-cli/Directory.Build.props:51 and pins 2.0.0-beta.10 in Directory.Packages.props:13. Impact: the list used to notify dependents of breaking changes misses a current one, and this change is breaking. Fix: restore the row after timewarp-jaribu. timewarp-builder task 031 already has a checklist item to remove the repo from lists when it is retired. Recurrence: none needed; that task owns the removal.

## Reviewer summary

Round 1 review of task 066 at c86fb9b. The source change is correct: LayoutBuilder, PanelBuilder, RuleBuilder and TableBuilder lose only their IBuilder<T> clause, and every method body and return type is unchanged. The package reference, its central version and both global usings are gone. No tracked file outside kanban history and the .memsearch memory logs names the package any more. A search of the Nuru, Jaribu, Ganda and Amuru checkouts found nobody using a Terminal builder through the interface. No replacement interface was added and no release was cut. The restatement matches the task, so there is no misread to record.

Two findings are open. M1: the recorded tests ran before the audit raised six package pins, including the Jaribu test framework, and they cover 28 of the 54 test files. The final tree's tests are therefore unrecorded. M2: the timewarp-builder row was dropped from the dependents list, but that repo still references TimeWarp.Terminal.

I did not run a build, a test or an audit; I read the diff, the recorded results, the walk journal and file timestamps. I added a Review section to work.md and left it unstaged. The branch is 4 commits behind master, and those commits touch only kanban files. No pull request exists yet, so there is no CI result.

## Reviewer detail

fix pass needed for open findings M1, M2
