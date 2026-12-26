# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 937c81226ca3f9e77c3e01e055223ebd4f85eaf0..0df4a7f58acdd400c6a2a2ded6855f2d0a139713
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-terminal-layout/widget-measure.cs:140

Violation, constructed. WidgetMeasure still assumes a borderless panel has no padding, but Panel now applies it. Trigger (constructed): a BorderStyle.None panel as a layout item; round 1 found none in the org's master checkouts. Impact: the natural width is 2*PaddingHorizontal cells short, so text that fitted on one line now wraps, and at minimum width the panel draws wider than its box. Fix: compute borderWidth as 0 or 2 in GetPanelMinWidth and GetPanelNaturalWidth, always add 2*padH, keep the header+6 rule for bordered panels only, and measure Panel.Header and Rule.Title through AnsiStringUtils.SingleLine. Recurrence: a layout-10-widgets test with a borderless panel at its natural width. Wontfix rationale: constructed trigger, recorded once; does not block. Unchanged by the fix pass.

### M2 — Severity: nit — Status: fixed

- Location: source/timewarp-terminal/widgets/table-widget.layout.cs:242

Opportunity. FormatCell held a second copy of the single-line rule for headers. Fixed in 4ee5888: the replacement is gone and the line reads `string header = cellValue;`. RenderRow is the only caller of FormatCell, and both isHeader: true calls to RenderRow pass HeaderCells(), which goes through HeaderText and AnsiStringUtils.SingleLine. The width calculation uses HeaderText too, so measured and drawn text match. Correction to round 1: it said existing table header tests cover this behavior; they do not, see M4.

### M3 — Severity: suggestion — Status: fixed

- Location: kanban/in-progress/075-correct-panels-and-rules/work.md:49

Opportunity. The recorded validation left out the layout package. Fixed: work.md now records passing runs of tests/layout-10-widgets.cs, tests/layout-08-min-width.cs, tests/layout-05-nesting.cs and tests/rendering-01-width-range.cs, the four files round 1 asked for, plus a rebuild, the table word-wrap test and the audit after the fix.

### M4 — Severity: nit — Status: wontfix

- Location: tests/table-widget-11-word-wrap.cs:109

Opportunity, constructed. No test renders a table header that contains a line break. Should_keep_headers_single_line_on_wrapped_columns uses a long header without one, and the other table tests put line breaks in data cells only. Trigger (constructed): a TableColumn header with a line break; a text search for column calls with a line break in the .cs files of the org's master checkouts found none. Impact: after M2, SingleLine in HeaderText is the only guard, and losing it would break the table frame with no failing test. The current code is correct by reading. Fix: add a table test with header `A\r\nB`, bordered and borderless, that expects one header line `A B`. Recurrence: that test. Wontfix rationale: constructed trigger, recorded once; does not block.

## Reviewer notes

Reviewed the delta 937c812..0df4a7f: one product line in table-widget.layout.cs and the updated work.md record. Traced every FormatCell and HeaderText use to confirm the removed replacement was redundant for bordered and borderless tables and for width calculation. Compared the recorded layout test runs with the list M3 asked for; all four are there and passing. Checked the goal restatement against task.md again and found no misread. Searched the tests for table headers with line breaks and found none, which corrects a statement in round 1 and is recorded as M4. No gates and no targeted command were run. Conclusion: M2 and M3 are fixed, M1 and M4 are wontfix as constructed triggers, and nothing is open.
