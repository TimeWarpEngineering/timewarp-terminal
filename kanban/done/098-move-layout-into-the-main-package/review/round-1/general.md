# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 69b966170adb03cb10ff77282ebf89c335be0b76..006817fbef30529e4df454fde8a3fab5169b4653
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: documentation/developer/guides/releasing.md:15

Opportunity. The rewritten bullet drops guidance that is still true: a project that must not ship sets IsPackable=false. What replaces it mostly repeats the bullet above about the version living in the props file. Trigger (produced only when someone adds a second project under source/): the author is not told how to keep it from shipping. Impact: small documentation loss, no effect on this release. Fix: move the IsPackable=false sentence into the 'Packable set is derived' bullet and delete the new bullet. Recurrence: none needed; the release gate already refuses a differing <Version>. Wontfix rationale: one project remains under source/, and the next bullet still says the packable set comes from IsPackable and that adding a project changes what ships.

### M2 — Severity: nit — Status: wontfix

- Location: kanban/in-progress/098-move-layout-into-the-main-package/work.md:33

Opportunity. The card says to run the tests, but the record lists only the 13 test files the change edits, and Notes says so. Trigger (produced): the remaining test files compile against the main assembly, which now has more public types, and no run of them is recorded. Impact: the record alone does not show the whole suite passing. Fix: run ./bin/dev test and record the result. Recurrence: CI runs the full suite. Wontfix rationale: seven of the nine moved files are identical and the other two differ only in comments, the facade change only adds members, every test that uses Layout was run, and a search of the other tests, samples and tools found no use of the moved type names as identifiers. The CI workflow runs build, samples and the full test command on the pull request before merge.

## Reviewer notes

Reviewed the full diff from master to 006817f, the card, the restatement, the recorded results, the moved Layout engine, measuring and extension code, the csproj, the CI workflow and the built nupkg.

Correctness: seven of the nine Layout files are identical renames. layout.cs gains only a Design region and widget-measure.cs changes only a comment. The two WriteLayout facade methods keep their signatures and still delegate to Instance. The main project's global usings already cover everything the old project's did, including TimeWarp.Flexbox. The package keeps its TimeWarp.Flexbox dependency, which the public builder API needs for FlexDirection. A search found no type name collisions in the other tests, samples or tools.

Removal: the project, its solution entry, InternalsVisibleTo, readme, coverage filter and the second project in the CI gate test are gone. Dropping that project from the gate test is not a weakened check, because the project no longer exists and the assertions are unchanged. The packable set is derived from source/, so no pack list needed an edit. No product file still refers to the old package.

Breaking change: removing TerminalLayout is intended and is described in Results. A search of the org's local master checkouts found only documentation, catalog and demo material, which agrees with the implementer's note.

The nuget.org deprecation step is in Results as the card asks. Two nits are recorded as wontfix (M1, M2). Nothing blocks the change.
