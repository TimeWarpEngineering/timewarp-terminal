# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: e5f87ccc023b0b7bef73aad514bd976a6305b681..9045a2940de9293c635397230f416359217f9529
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
| nit | 1 | 0 | 2 |

## Issues


### M1 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-terminal/widgets/ansi-string-utils.cs:57

Opportunity (documentation drift). The StripAnsiCodes summary was narrowed to supported CSI, OSC and two-byte ESC sequences, but the returns text on the same member still says 'The text with all ANSI escape codes removed'. documentation/styling.md:107 also says 'Strip all ANSI codes', and styling.md:117 describes SplitLines without the new tab expansion. Trigger (produced): anyone reading IntelliSense or styling.md. Impact: the overclaim RR-ansi-text-05 set out to remove remains on the public API, and a visible SplitLines behavior change is undocumented. Fix: say 'supported escape sequences removed' in the returns text and in styling.md:107, and add 'each tab becomes four spaces' to the SplitLines comment at styling.md:117. Recurrence: none worth automating; this is wording.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/076-measure-text-as-the-design-regions-say/work.md

Opportunity (thin recorded result). The How to validate section records only unicode-width-01, ansi-string-utils-04 and panel-widget-01. The new width table and tab expansion also feed table measurement and rendering (table-widget.widths.cs:105, table-widget.layout.cs:257), layout (widget-measure.cs:102), and the wrap and truncate helpers. No run is recorded for the tests that cover them, such as ansi-string-utils-02 and 03, table-widget-06 and 11, layout-04, 06 and 10, and panel-widget-03, and no full test run is recorded. Trigger (produced): this change. Impact: the record does not show that existing emoji, table and layout expectations still hold after 250 lines of ranges were replaced. Fix: the implementer runs ./bin/dev test, or those files, and records the result in work.md. The reviewer did not run them. Recurrence: CI runs the suite on the pull request.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-terminal/widgets/table-widget.layout.cs:145

Violation, constructed. A tab in a table header, a panel header or a rule title still counts as zero cells, because those labels do not pass through SplitLines, so the header row or border can misalign. Trigger (constructed): a label containing a tab; no org caller is known to do this, and the card itself marks RR-ansi-text-04 as constructed. Impact: misaligned header row or border. Fix, if ever wanted: expand tabs in the AnsiStringUtils.SingleLine helper that task 075 added on master, which all three labels use there. Recurrence: a header test with a tab. Wontfix rationale: constructed trigger, and the card scopes the fix to SplitLines; recorded once, does not block.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: tools/generate-unicode-width.py:1

Opportunity. The table generator is Python, while the repo's other tooling is C# and the tw-runfiles skill prefers runfiles over Python scripts for CLI tools. Trigger (produced): the next Unicode version refresh. Impact: a maintainer needs Python 3 for that refresh; build, tests and CI do not use the script. Fix, if ever wanted: port it to a C# runfile. Recurrence: an audit check for Python files under tools/, if the org wants the rule enforced. Wontfix rationale: it is a short, standard-library-only maintenance script with pinned input hashes, its output was verified correct, and other org repos keep Python maintenance scripts; does not block.

## Reviewer summary

Round 1 review of 9045a29 found no bugs. Two small findings are open, so I am asking for a fix pass.

All three card items are done as asked:
- **Width table:** it now comes from the Unicode 16 data and is read with a binary search.
- **Tabs:** SplitLines expands each tab to four spaces, and the Design region records that width.
- **Escape sequences:** the Design claim is narrowed to the forms the regex handles.

The implementer's restatement matches the task, so there is no misread to record.

Open findings:
- **M1 (nit):** the StripAnsiCodes returns text and documentation/styling.md still describe the old behavior.
- **M2 (suggestion):** the recorded results cover three test files. They leave out the table, layout and emoji-width tests that this change reaches.

Recorded as wontfix:
- **M3 (nit):** tabs in table headers, panel headers and rule titles still count as zero cells. This is a constructed trigger.
- **M4 (nit):** the generator is a Python script in a repo whose other tools are C#.

I ran one targeted read-only check. A Python script compared the checked-in table with Python's own Unicode 16.0.0 data, to rule out missing or extra ranges. All 182,745 code points agree. The only additions to the East Asian Wide and Fullwidth set are the 26 regional indicators, which are wide by emoji presentation. I did not run the build, tests or audit.

The branch is 11 commits behind master, which now includes task 075's panel and rule changes. A trial merge reported no conflicts, but the merged code has not been built or tested here.

I added the round 1 review status to Results in work.md and left it unstaged.

## Reviewer detail

fix pass needed for open findings M1, M2
