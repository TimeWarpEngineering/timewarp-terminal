# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 69b966170adb03cb10ff77282ebf89c335be0b76..006817fbef30529e4df454fde8a3fab5169b4653
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 2 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: documentation/developer/guides/releasing.md:15

Opportunity. The rewritten bullet drops guidance that is still true: a project that must not ship sets IsPackable=false. What replaces it mostly repeats the bullet above about the version living in the props file. Trigger (produced only when someone adds a second project under source/): the author is not told how to keep it from shipping. Impact: small documentation loss, no effect on this release. Fix: move the IsPackable=false sentence into the 'Packable set is derived' bullet and delete the new bullet. Recurrence: none needed; the release gate already refuses a differing <Version>. Wontfix rationale: one project remains under source/, and the next bullet still says the packable set comes from IsPackable and that adding a project changes what ships.

### M2 — Severity: nit — Status: wontfix

- Axis: general
- Location: kanban/in-progress/098-move-layout-into-the-main-package/work.md:33

Opportunity. The card says to run the tests, but the record lists only the 13 test files the change edits, and Notes says so. Trigger (produced): the remaining test files compile against the main assembly, which now has more public types, and no run of them is recorded. Impact: the record alone does not show the whole suite passing. Fix: run ./bin/dev test and record the result. Recurrence: CI runs the full suite. Wontfix rationale: seven of the nine moved files are identical and the other two differ only in comments, the facade change only adds members, every test that uses Layout was run, and a search of the other tests, samples and tools found no use of the moved type names as identifiers. The CI workflow runs build, samples and the full test command on the pull request before merge.

## Reviewer summary

I reviewed task 098 at 006817f against the card and the implementer's restatement. The restatement matches the card, so I recorded no misread.

The move is correct. Seven of the nine Layout files are byte-identical renames; the other two changed only in Design comments. `TerminalLayout.WriteLayout` is now `Terminal.WriteLayout`, with the same two signatures and the same delegation. The old project, its `InternalsVisibleTo` entry, its solution entry, and its CI gate and coverage references are gone. No product file still refers to the old package.

The nupkg in `artifacts/packages` is the only one there, and it depends on TimeWarp.Flexbox. The Design region in `layout.cs` says why Layout belongs in the main package.

I found no bugs. Two nits are recorded as wontfix, so nothing is open:
- **M1:** `releasing.md` lost the `IsPackable=false` guidance.
- **M2:** the recorded runs cover the 13 edited test files, not the full suite.

I did not run a build, tests or an audit. I relied on the recorded results, and on the CI workflow, which runs the full suite on the pull request. I added the review disposition to `## Results` in `work.md`.

Follow-ups:
- After the release, Steven should deprecate `TimeWarp.Terminal.Layout` on nuget.org.
- The timewarp-software catalog pages and the timewarp-jenzi demo still name the old package.
- To-do card 078 still cites a file path under the old Layout folder.
