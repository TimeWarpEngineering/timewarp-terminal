# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 9045a2940de9293c635397230f416359217f9529..9c83b53bbb82669a8647b73170a490f5e4dcb5e0
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: fixed

- Location: source/timewarp-terminal/widgets/ansi-string-utils.cs:57

Opportunity (documentation drift). The StripAnsiCodes returns text and documentation/styling.md claimed that all ANSI codes are removed, and styling.md did not mention tab expansion in SplitLines. Fixed in 17a5985: the returns text says 'supported escape sequences removed', styling.md names the supported CSI, OSC and two-byte ESC sequences, and the SplitLines comment says each tab becomes four spaces.

### M2 — Severity: suggestion — Status: fixed

- Location: kanban/in-progress/076-measure-text-as-the-design-regions-say/work.md

Opportunity (thin recorded result). The validation record left out the table, layout, wrap and emoji-width tests that the new width table and tab expansion reach. Fixed: work.md now records passing runs for all eight files named in round 1 plus the original three, 98 tests in total. The recorded counts match the test methods in each file.

### M3 — Severity: nit — Status: wontfix

- Location: source/timewarp-terminal/widgets/table-widget.layout.cs:145

Violation, constructed. A tab in a table header, a panel header or a rule title still counts as zero cells, because those labels do not pass through SplitLines, so the header row or border can misalign. Trigger (constructed): a label containing a tab; no org caller is known to do this. Impact: misaligned header row or border. Fix, if ever wanted: expand tabs in the AnsiStringUtils.SingleLine helper that task 075 added on master. Recurrence: a header test with a tab. Wontfix rationale: constructed trigger, and the card scopes the fix to SplitLines; recorded once, does not block.

### M4 — Severity: nit — Status: wontfix

- Location: tools/generate-unicode-width.py:1

Opportunity. The table generator is Python, while the repo's other tooling is C# and the tw-runfiles skill prefers runfiles. Trigger (produced): the next Unicode version refresh. Impact: a maintainer needs Python 3 for that refresh; build, tests and CI do not use the script. Fix, if ever wanted: port it to a C# runfile. Recurrence: an audit check for Python files under tools/, if the org wants the rule enforced. Wontfix rationale: it is a short, standard-library-only maintenance script with pinned input hashes, and its output was verified correct in round 1; does not block.

## Reviewer notes

Reviewed the delta from 9045a29 to 9c83b53: one doc comment in ansi-string-utils.cs, two comments in documentation/styling.md, and the task's kanban files. No executable code changed. The new wording matches the regex and the four-space tab expansion, and a search of the source and documentation found no remaining claim that all ANSI codes are stripped. The validation record now covers the wrap, emoji-width, table, layout and panel consumers named in M2, and its per-file counts match the test methods and add up to 98. The record does not include a full test run; CI covers that. A trial merge with master reported no conflicts; the merged result was not built or tested. The implementer's restatement still matches the task. Conclusion: M1 and M2 are fixed, M3 and M4 stay wontfix, and there are no new findings.
