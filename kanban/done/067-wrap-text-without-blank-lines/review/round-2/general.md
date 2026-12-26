# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: d1d2b4803712b5ef7d798ef4ac61e77b5d68e4f2..6627974a684a8328b64d3ccd937f9f0001419168
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: suggestion — Status: fixed

- Location: source/timewarp-terminal/widgets/table-widget.layout.cs:253

Opportunity. Two source comments no longer matched the wrap rule. Fixed in 69db94a: the FormatCell comment now says a wrapped piece keeps its separator unless it fills the line, and that the missing space then falls beyond the ellipsis cut. The Design region in ansi-string-utils.cs now says breakable whitespace, names U+00A0, U+2007 and U+202F, and says an overflowing separator is dropped. A new test in tests/table-widget-12-max-lines.cs pins 'one Hello World' at width 5 with MaxLines 2 as 'one' and 'Hell…'. The one case the comment does not cover is M4.

### M2 — Severity: suggestion — Status: fixed

- Location: kanban/in-progress/067-wrap-text-without-blank-lines/work.md:42

Opportunity. The recorded validation did not cover the existing widget tests. Fixed in 69db94a: '### How to validate' now records passing runs of ansi-string-utils-04, table-widget-10, -11 and -12, panel-widget-01, -02 and -03, layout-05 and layout-10. The run exposed two stale expectations in tests/table-widget-11-word-wrap.cs. The corrections are valid: 'alpha beta' is exactly 10 cells and now stays on one line, so the layout fixture takes 9 lines instead of 10. work.md states the reason, so this is a deliberate expectation change and not a weakened test.

### M3 — Severity: nit — Status: wontfix

- Location: source/timewarp-terminal/widgets/ansi-string-utils.wrap.cs:76

Violation, constructed. Leading indentation can still become a whitespace-only first line. Trigger (constructed): the text starts with spaces and the first word does not fit beside them, for example '  foobar' at width 6. Impact: one blank-looking line in a narrow column or panel. Fix: when the current line holds only break spaces and the next word does not fit, discard those spaces instead of starting a new line. Recurrence: an indented sample in tests/rendering-01-width-range.cs. Wontfix rationale: constructed trigger, behavior older than this change, recorded once; does not block.

### M4 — Severity: nit — Status: wontfix

- Location: source/timewarp-terminal/widgets/ansi-string-utils.wrap.cs:93

Violation, constructed. Dropping a separator wider than one cell can join two words. Trigger (constructed): a word leaves one free cell on the line, a two-cell ideographic space U+3000 follows, and the next word is one cell wide. The separator is dropped because it overflows, but the line is not ended, so the next word is appended to it. A targeted probe runfile, run to check this one suspected bug, gave WrapText('abcd' + U+3000 + 'e fg', 5) => ['abcde ', 'fg'] (the trailing space is by reading; the probe printed 'abcde|fg' style output without quoting it) and WrapText('abcdefghi' + U+3000 + 'j', 5) => ['abcde', 'fghij']. By reading, the old code kept the U+3000 by moving it to the next line, so this change introduced the merge. Impact: a word boundary is lost in the rendered text. Fix: when a separator is dropped because it overflows, treat the line as full so the next visible word starts a new line. Recurrence: a U+3000 case in tests/ansi-string-utils-02-wrap-text.cs. A search of C#, Markdown, JSON and Razor files in the TimeWarp master worktrees found U+3000 only in timewarp-pele test patterns, test fixtures and a review note, and I found no code that wraps such text. Wontfix rationale: constructed trigger, recorded once; does not block.

## Reviewer notes

Reviewed the fix delta d1d2b48..6627974: two comment edits, two corrected expectations in table-widget-11, one new MaxLines test, and the updated work record. I also reread the full source diff behind the comments.

The comments now match the code for one-cell separators. I traced the new MaxLines test through FormatCell: the overflow pieces 'Hello' and 'World' join to 'HelloWorld', and the cut at width 5 gives 'Hell…', as the test expects. I recomputed both changed table expectations by hand, and they follow from an exact-fit word staying on its line.

Checking the claim that a missing space always falls beyond the cut led to M4. A two-cell separator can be dropped while one cell is still free, and the next one-cell word then joins the line. A probe confirmed it. The trigger is constructed, so it is recorded as wontfix.

The recorded runs cover every suite round 1 named as the minimum. The remaining layout suites have no recorded run; a search found only two short two-word labels in them, so I raised no finding.

The restatement in work.md matches the task. Conclusion: M1 and M2 are fixed and nothing is open.
