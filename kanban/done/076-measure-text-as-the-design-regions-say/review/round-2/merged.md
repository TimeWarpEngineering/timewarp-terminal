# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 9045a2940de9293c635397230f416359217f9529..9c83b53bbb82669a8647b73170a490f5e4dcb5e0
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 1 | 0 |
| nit | 0 | 1 | 2 |

## Issues


### M1 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-terminal/widgets/ansi-string-utils.cs:57

Opportunity (documentation drift). The StripAnsiCodes returns text and documentation/styling.md claimed that all ANSI codes are removed, and styling.md did not mention tab expansion in SplitLines. Fixed in 17a5985: the returns text says 'supported escape sequences removed', styling.md names the supported CSI, OSC and two-byte ESC sequences, and the SplitLines comment says each tab becomes four spaces.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: kanban/in-progress/076-measure-text-as-the-design-regions-say/work.md

Opportunity (thin recorded result). The validation record left out the table, layout, wrap and emoji-width tests that the new width table and tab expansion reach. Fixed: work.md now records passing runs for all eight files named in round 1 plus the original three, 98 tests in total. The recorded counts match the test methods in each file.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-terminal/widgets/table-widget.layout.cs:145

Violation, constructed. A tab in a table header, a panel header or a rule title still counts as zero cells, because those labels do not pass through SplitLines, so the header row or border can misalign. Trigger (constructed): a label containing a tab; no org caller is known to do this. Impact: misaligned header row or border. Fix, if ever wanted: expand tabs in the AnsiStringUtils.SingleLine helper that task 075 added on master. Recurrence: a header test with a tab. Wontfix rationale: constructed trigger, and the card scopes the fix to SplitLines; recorded once, does not block.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: tools/generate-unicode-width.py:1

Opportunity. The table generator is Python, while the repo's other tooling is C# and the tw-runfiles skill prefers runfiles. Trigger (produced): the next Unicode version refresh. Impact: a maintainer needs Python 3 for that refresh; build, tests and CI do not use the script. Fix, if ever wanted: port it to a C# runfile. Recurrence: an audit check for Python files under tools/, if the org wants the rule enforced. Wontfix rationale: it is a short, standard-library-only maintenance script with pinned input hashes, and its output was verified correct in round 1; does not block.

## Reviewer summary

Round 2 review of 9c83b53 is finished. Both open findings are fixed, there are no new ones, and the disposition is accepted-exceptions.

- **M1 (fixed):** the StripAnsiCodes returns text and documentation/styling.md now say only supported escape sequences are removed. The styling guide also says each tab becomes four spaces.
- **M2 (fixed):** work.md now records passing runs for 11 test files, 98 tests in total, covering wrapping, emoji width, tables, layouts and panels. The recorded counts match the number of test methods in those files.
- **M3 and M4 (nits)** stay wontfix, for the reasons given in round 1.

The fix changed only one doc comment, the styling guide and the task's kanban files. No product behavior changed since round 1. The implementer's restatement matches the task, so there is no misread to record.

I did not run the build, tests or audit. The implementer recorded those 11 test files, not a full test run, so CI on the pull request is the full check.

The branch is 14 commits behind master. A trial merge produced no conflicts, but the merged code has not been built or tested here.

I added the round 2 result and final disposition to Results in work.md and left the file unstaged for the host.
