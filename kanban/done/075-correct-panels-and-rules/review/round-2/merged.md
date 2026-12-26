# Review round 2 — merged

Written by the host from review/round-2/verdict.json.

- Scope reviewed: 937c81226ca3f9e77c3e01e055223ebd4f85eaf0..0df4a7f58acdd400c6a2a2ded6855f2d0a139713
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


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-terminal-layout/widget-measure.cs:140

Violation, constructed. WidgetMeasure still assumes a borderless panel has no padding, but Panel now applies it. Trigger (constructed): a BorderStyle.None panel as a layout item; round 1 found none in the org's master checkouts. Impact: the natural width is 2*PaddingHorizontal cells short, so text that fitted on one line now wraps, and at minimum width the panel draws wider than its box. Fix: compute borderWidth as 0 or 2 in GetPanelMinWidth and GetPanelNaturalWidth, always add 2*padH, keep the header+6 rule for bordered panels only, and measure Panel.Header and Rule.Title through AnsiStringUtils.SingleLine. Recurrence: a layout-10-widgets test with a borderless panel at its natural width. Wontfix rationale: constructed trigger, recorded once; does not block. Unchanged by the fix pass.

### M2 — Severity: nit — Status: fixed

- Axis: general
- Location: source/timewarp-terminal/widgets/table-widget.layout.cs:242

Opportunity. FormatCell held a second copy of the single-line rule for headers. Fixed in 4ee5888: the replacement is gone and the line reads `string header = cellValue;`. RenderRow is the only caller of FormatCell, and both isHeader: true calls to RenderRow pass HeaderCells(), which goes through HeaderText and AnsiStringUtils.SingleLine. The width calculation uses HeaderText too, so measured and drawn text match. Correction to round 1: it said existing table header tests cover this behavior; they do not, see M4.

### M3 — Severity: suggestion — Status: fixed

- Axis: general
- Location: kanban/in-progress/075-correct-panels-and-rules/work.md:49

Opportunity. The recorded validation left out the layout package. Fixed: work.md now records passing runs of tests/layout-10-widgets.cs, tests/layout-08-min-width.cs, tests/layout-05-nesting.cs and tests/rendering-01-width-range.cs, the four files round 1 asked for, plus a rebuild, the table word-wrap test and the audit after the fix.

### M4 — Severity: nit — Status: wontfix

- Axis: general
- Location: tests/table-widget-11-word-wrap.cs:109

Opportunity, constructed. No test renders a table header that contains a line break. Should_keep_headers_single_line_on_wrapped_columns uses a long header without one, and the other table tests put line breaks in data cells only. Trigger (constructed): a TableColumn header with a line break; a text search for column calls with a line break in the .cs files of the org's master checkouts found none. Impact: after M2, SingleLine in HeaderText is the only guard, and losing it would break the table frame with no failing test. The current code is correct by reading. Fix: add a table test with header `A\r\nB`, bordered and borderless, that expects one header line `A B`. Recurrence: that test. Wontfix rationale: constructed trigger, recorded once; does not block.

## Reviewer summary

Round 2 review of task 075 at 0df4a7f: the fix pass resolved both open findings, and nothing is open. The disposition is accepted-exceptions, for two nits.

- M2 is fixed. The table no longer replaces line endings a second time. Both the bordered and borderless paths get header text from HeaderCells, which uses the shared SingleLine helper.
- M3 is fixed. work.md now records passing runs of the four layout test files named in round 1, plus a clean build and an audit with zero failures.
- M1 stays wontfix. The layout package still measures a borderless panel without its padding, so its text can wrap in a layout where it fitted before this task. Round 1 found no org repo that draws one there.
- M4 is new and wontfix. No test renders a table header that contains a line break. Round 1 said in M2 that existing tests cover this, and that was wrong. The code is correct by reading, and a text search of the org's master checkouts for column calls with a line break in the header found none.

I reviewed only the change since round 1. I did not run the build, tests or audit, and relied on the implementer's record for those. I updated the review section of work.md and wrote review/disposition.md; both are unstaged for the host.

Follow-up if wanted: M1 and M4 are both small, M1 in widget-measure.cs and M4 one added table test.
