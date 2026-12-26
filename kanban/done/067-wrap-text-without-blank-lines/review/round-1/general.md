# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 4d40e81f251fda39708a6665e9996b9da0f6223f..d1d2b4803712b5ef7d798ef4ac61e77b5d68e4f2
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-terminal/widgets/table-widget.layout.cs:253

Opportunity. This change makes two source comments false. (1) FormatCell says 'Pieces of one explicit line already carry the whitespace they broke at', and the MaxLines join relies on that to add no space between pieces. WrapText now drops a separator that would overflow, so a piece can end without it. (2) The Design region at source/timewarp-terminal/widgets/ansi-string-utils.cs:15 says WrapText tokenizes on whitespace in the visible text; it now tokenizes only on breakable whitespace. Trigger (produced): any wrapped cell with an exact-fit word, for example 'Hello World' at width 5, gives 'Hello' and 'World' with no space. Impact: the rendered output is still right today, by reading, because a one-cell separator is dropped only after a full line, so the joined overflow is cut before the missing space. The comment gives a different, now wrong, reason, and a later edit to the join could merge words. Fix: change comments only. In FormatCell, say that a piece keeps its separator unless the line was already full, and that the missing space then falls past the ellipsis cut. In the Design region, say breakable whitespace, that U+00A0, U+2007 and U+202F never break, and that an overflowing separator is dropped. Recurrence: a MaxLines case in tests/table-widget-12-max-lines.cs with an exact-fit first overflow piece would pin the behavior.

### M2 — Severity: suggestion — Status: open

- Location: kanban/in-progress/067-wrap-text-without-blank-lines/work.md:31

Opportunity. The recorded validation does not cover the whole change. WrapText feeds Table, Panel, Layout and WrapLines, but '### How to validate' records only the build, tests/ansi-string-utils-02-wrap-text.cs, the new tests/rendering-01-width-range.cs, and the audit. The host verify log shows the audit and attest, and no test run. Trigger (produced): this change alters line breaks in every wrapping widget. Impact: a changed expectation in an existing widget test would first show up in CI. Fix: run ./bin/dev test, or at least ansi-string-utils-04-split-lines, table-widget-10, -11 and -12, panel-widget-01, -02 and -03, layout-05 and layout-10, and record the command and result under '### How to validate'. Recurrence: record the full test run whenever a shared text helper changes.

### M3 — Severity: nit — Status: wontfix

- Location: source/timewarp-terminal/widgets/ansi-string-utils.wrap.cs:76

Violation, constructed. Leading indentation can still become a whitespace-only first line, against the rule 'wrapping never adds a blank line'. Trigger (constructed): the text starts with spaces and the first word does not fit beside them. A targeted probe runfile, run to check this one suspected bug, gave WrapText('  foobar', 6) => ['  ', 'foobar'] and WrapText('    timewarp-terminal-layout', 20) => ['    ', 'timewarp-terminal-la', 'yout']. By reading, the old code gave the same first line for '  foobar'. A search of the ganda, nuru, flexbox, amuru and jaribu sources for wrapping columns, panels and WrapText or WrapLines calls named no caller that passes indented text. Impact: one blank-looking line in a narrow column or panel. The new width test does not see it because its text never starts with a space. Fix: when the current line holds only break spaces and the next word does not fit, discard those spaces instead of starting a new line. Recurrence: an indented sample in tests/rendering-01-width-range.cs. Wontfix rationale: constructed trigger, behavior older than this change, recorded once; does not block.

## Reviewer notes

Reviewed the full source and test diff against task.md, the implementer restatement, and the accepted review findings from task 065. I traced WrapText through exact fits, runs of spaces, long words split by grapheme, wide graphemes that are dropped, ANSI codes before and after a separator, zero-width separators such as tabs, and separators wider than one cell. Removing both leading trims is sound: after a line break the next thing appended is a non-empty word, so a separator starts a line only at the start of the text or, by the probe, after a too-wide grapheme is dropped at width 1. IsBreakSpace excludes U+00A0, U+2007 and U+202F and is the only whitespace test left in source. SGR and hyperlink state is still updated before the separator is appended.

I followed the callers. Panel and Layout use WrapLines, and Table calls WrapText per explicit line. The Table MaxLines join assumed each piece keeps its separator. By reading, the output stays correct, but the comment is now wrong (M1). By reading, the expectations in table-widget-12-max-lines still hold.

The new width test uses a fixed sequence, covers table, panel and layout from width 8 to 48, and checks every content line. No existing assertion was loosened. The recorded validation leaves out the existing widget suites (M2). A leading indent can still produce a whitespace-only line, as before this change (M3, constructed, wontfix).

Conclusion: the behavior is correct for the card's cases; a small fix pass on comments and the validation record is needed.
