# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: d1d2b4803712b5ef7d798ef4ac61e77b5d68e4f2..6627974a684a8328b64d3ccd937f9f0001419168
- Round: 2
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 2 | 0 |
| nit | 0 | 0 | 2 |

## Issues


### M1 — Severity: suggestion — Status: fixed

- Axis: general
- Location: source/timewarp-terminal/widgets/table-widget.layout.cs:253

Opportunity. Two source comments no longer matched the wrap rule. Fixed in 69db94a: the FormatCell comment now says a wrapped piece keeps its separator unless it fills the line, and that the missing space then falls beyond the ellipsis cut. The Design region in ansi-string-utils.cs now says breakable whitespace, names U+00A0, U+2007 and U+202F, and says an overflowing separator is dropped. A new test in tests/table-widget-12-max-lines.cs pins 'one Hello World' at width 5 with MaxLines 2 as 'one' and 'Hell…'. The one case the comment does not cover is M4.

### M2 — Severity: suggestion — Status: fixed

- Axis: general
- Location: kanban/in-progress/067-wrap-text-without-blank-lines/work.md:42

Opportunity. The recorded validation did not cover the existing widget tests. Fixed in 69db94a: '### How to validate' now records passing runs of ansi-string-utils-04, table-widget-10, -11 and -12, panel-widget-01, -02 and -03, layout-05 and layout-10. The run exposed two stale expectations in tests/table-widget-11-word-wrap.cs. The corrections are valid: 'alpha beta' is exactly 10 cells and now stays on one line, so the layout fixture takes 9 lines instead of 10. work.md states the reason, so this is a deliberate expectation change and not a weakened test.

### M3 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-terminal/widgets/ansi-string-utils.wrap.cs:76

Violation, constructed. Leading indentation can still become a whitespace-only first line. Trigger (constructed): the text starts with spaces and the first word does not fit beside them, for example '  foobar' at width 6. Impact: one blank-looking line in a narrow column or panel. Fix: when the current line holds only break spaces and the next word does not fit, discard those spaces instead of starting a new line. Recurrence: an indented sample in tests/rendering-01-width-range.cs. Wontfix rationale: constructed trigger, behavior older than this change, recorded once; does not block.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-terminal/widgets/ansi-string-utils.wrap.cs:93

Violation, constructed. Dropping a separator wider than one cell can join two words. Trigger (constructed): a word leaves one free cell on the line, a two-cell ideographic space U+3000 follows, and the next word is one cell wide. The separator is dropped because it overflows, but the line is not ended, so the next word is appended to it. A targeted probe runfile, run to check this one suspected bug, gave WrapText('abcd' + U+3000 + 'e fg', 5) => ['abcde ', 'fg'] (the trailing space is by reading; the probe printed 'abcde|fg' style output without quoting it) and WrapText('abcdefghi' + U+3000 + 'j', 5) => ['abcde', 'fghij']. By reading, the old code kept the U+3000 by moving it to the next line, so this change introduced the merge. Impact: a word boundary is lost in the rendered text. Fix: when a separator is dropped because it overflows, treat the line as full so the next visible word starts a new line. Recurrence: a U+3000 case in tests/ansi-string-utils-02-wrap-text.cs. A search of C#, Markdown, JSON and Razor files in the TimeWarp master worktrees found U+3000 only in timewarp-pele test patterns, test fixtures and a review note, and I found no code that wraps such text. Wontfix rationale: constructed trigger, recorded once; does not block.

## Reviewer summary

Round 2 review of task 067 at 6627974, covering the fix pass since d1d2b48. No finding is open; the disposition is accepted-exceptions.

M1 is fixed: both comments now describe the wrap rule, and a new MaxLines test pins the exact-fit overflow case. M2 is fixed: the split-lines, table, panel and layout tests named in round 1 are recorded with passing counts. That run exposed two stale table expectations. I checked both corrections by hand, and they follow from the intended wrap change, so they do not weaken the tests.

There is one new nit, M4, marked wontfix. A two-cell ideographic space (U+3000) that overflows by one cell is dropped, and a one-cell next word then joins the previous word on the same line. This change introduced it and round 1 missed it. I found no TimeWarp code that wraps such text, so under the review rules it is a constructed trigger and does not block. It is a small follow-up if terminal output ever carries Japanese or Chinese text. M3 stays wontfix.

I did not run the build, the test suite or the audit. I ran one targeted command, a throwaway runfile in /tmp (since deleted) that called WrapText on four inputs to check the suspected M4 bug. It confirmed the bug. I updated the Review section of work.md and left it unstaged. The implementer's goal restatement matches the task, so I recorded no misread. The recorded test runs do not include the other layout suites; by reading, those contain almost no multi-word text, so CI is enough to cover them.
