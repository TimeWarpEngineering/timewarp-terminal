# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 4d40e81f251fda39708a6665e9996b9da0f6223f..c86fb9ba82b0f6176c1a9b6bb447ea0a62d2a89f
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: Directory.Packages.props:14

Opportunity. The recorded validation does not cover the tree this branch ships. Trigger (produced): work.md says the audit updated central package versions after the test run. That raised Jaribu beta.25 to beta.27, Nuru and Nuru.DevCli beta.28 to beta.31, Amuru and Amuru.Tools beta.17 to beta.18, and Build.Tasks beta.4 to beta.5. Directory.Packages.props was written at 00:52:52, while the Layout project.assets.json still dates from 00:46:51, so Layout was not restored on the new pins. The recorded run also covers 28 of the 54 test files, although the checklist item 'Build and run the tests and the samples' is ticked. Impact: nothing on record shows that the tests pass on the shipped test framework version or that Layout builds with the shipped Build.Tasks. Fix: on the final pins, run ./bin/dev build, the full ./bin/dev test and the samples, then replace the stale lines under How to validate with those results. Keep the pin bumps; they are audit policy. Recurrence: run the audit fix before the final build and test.

### M2 — Severity: nit — Status: open

- Location: documentation/dependents.md:16

Opportunity, documentation drift. The change deleted the timewarp-builder row from Known Dependents. That row records a repo that consumes TimeWarp.Terminal, not a dependency on the TimeWarp.Builder package. Trigger (produced): timewarp-builder master still references TimeWarp.Terminal in tools/dev-cli/Directory.Build.props:51 and pins 2.0.0-beta.10 in Directory.Packages.props:13. Impact: the list used to notify dependents of breaking changes misses a current one, and this change is breaking. Fix: restore the row after timewarp-jaribu. timewarp-builder task 031 already has a checklist item to remove the repo from lists when it is retired. Recurrence: none needed; that task owns the removal.

## Reviewer notes

Reviewed the full master...HEAD diff against the task, the implementer restatement and the recorded results. Correctness: the four builder declarations lose only the interface clause; Build() and the fluent methods are untouched. The package reference, central version and both global usings are removed, and the TimeWarp.Flexbox reference that remains matches the readme's new dependency sentence. Leftover search: no tracked source, test, sample or documentation file names TimeWarp.Builder; only .memsearch memory logs and kanban history do. Consumers: the Nuru, Jaribu, Ganda and Amuru checkouts have no IBuilder<Panel|Table|Rule|Layout> use; Nuru implements INestedBuilder on its own types only. The version is 2.0.0-beta.11 and the newest tag is v2.0.0-beta.10, so the break rides an unreleased version. Constraints hold: no replacement interface and no release. Validation record: it predates the shipped package pins and covers about half of the test files (M1). Documentation: one dependents row was removed that is still true (M2). Conclusion: the code is sound; the record and one documentation row need a short fix pass.
