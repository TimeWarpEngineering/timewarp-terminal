# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 4d40e81f251fda39708a6665e9996b9da0f6223f..d1d2b4803712b5ef7d798ef4ac61e77b5d68e4f2
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 2 | 0 | 0 |
| nit | 0 | 0 | 1 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-terminal/widgets/table-widget.layout.cs:253

Opportunity. This change makes two source comments false. (1) FormatCell says 'Pieces of one explicit line already carry the whitespace they broke at', and the MaxLines join relies on that to add no space between pieces. WrapText now drops a separator that would overflow, so a piece can end without it. (2) The Design region at source/timewarp-terminal/widgets/ansi-string-utils.cs:15 says WrapText tokenizes on whitespace in the visible text; it now tokenizes only on breakable whitespace. Trigger (produced): any wrapped cell with an exact-fit word, for example 'Hello World' at width 5, gives 'Hello' and 'World' with no space. Impact: the rendered output is still right today, by reading, because a one-cell separator is dropped only after a full line, so the joined overflow is cut before the missing space. The comment gives a different, now wrong, reason, and a later edit to the join could merge words. Fix: change comments only. In FormatCell, say that a piece keeps its separator unless the line was already full, and that the missing space then falls past the ellipsis cut. In the Design region, say breakable whitespace, that U+00A0, U+2007 and U+202F never break, and that an overflowing separator is dropped. Recurrence: a MaxLines case in tests/table-widget-12-max-lines.cs with an exact-fit first overflow piece would pin the behavior.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/067-wrap-text-without-blank-lines/work.md:31

Opportunity. The recorded validation does not cover the whole change. WrapText feeds Table, Panel, Layout and WrapLines, but '### How to validate' records only the build, tests/ansi-string-utils-02-wrap-text.cs, the new tests/rendering-01-width-range.cs, and the audit. The host verify log shows the audit and attest, and no test run. Trigger (produced): this change alters line breaks in every wrapping widget. Impact: a changed expectation in an existing widget test would first show up in CI. Fix: run ./bin/dev test, or at least ansi-string-utils-04-split-lines, table-widget-10, -11 and -12, panel-widget-01, -02 and -03, layout-05 and layout-10, and record the command and result under '### How to validate'. Recurrence: record the full test run whenever a shared text helper changes.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-terminal/widgets/ansi-string-utils.wrap.cs:76

Violation, constructed. Leading indentation can still become a whitespace-only first line, against the rule 'wrapping never adds a blank line'. Trigger (constructed): the text starts with spaces and the first word does not fit beside them. A targeted probe runfile, run to check this one suspected bug, gave WrapText('  foobar', 6) => ['  ', 'foobar'] and WrapText('    timewarp-terminal-layout', 20) => ['    ', 'timewarp-terminal-la', 'yout']. By reading, the old code gave the same first line for '  foobar'. A search of the ganda, nuru, flexbox, amuru and jaribu sources for wrapping columns, panels and WrapText or WrapLines calls named no caller that passes indented text. Impact: one blank-looking line in a narrow column or panel. The new width test does not see it because its text never starts with a space. Fix: when the current line holds only break spaces and the next word does not fit, discard those spaces instead of starting a new line. Recurrence: an indented sample in tests/rendering-01-width-range.cs. Wontfix rationale: constructed trigger, behavior older than this change, recorded once; does not block.

## Reviewer summary

Round 1 review of task 067 at d1d2b48. The wrap fix is correct for the cases the card names. An exact-fit word stays on its line, an overflowing separator is dropped (also after a long word is split), and the three non-breaking spaces stay inside words. The implementer's goal restatement matches the task, so no misread was recorded.

Two suggestions are open. M1: two source comments no longer match the new wrap rule. M2: the work record shows no run of the existing table, panel, layout and split-lines tests, although all of those paths use WrapText. One nit, M3, is wontfix: indented text whose first word does not fit beside the indent still produces a whitespace-only first line. The old code did the same, and I found no TimeWarp code that wraps indented text.

I did not run the build, the test suite or the audit. I ran one targeted command, a throwaway runfile in /tmp (since deleted) that called WrapText on eight inputs to check the suspected leading-indent blank line. That probe confirmed M3 and showed the exact-fit cases working. I added a Review section to work.md and left it unstaged. The branch is 3 commits behind master; those commits touch only kanban files.

## Reviewer detail

fix pass needed for open findings M1, M2
