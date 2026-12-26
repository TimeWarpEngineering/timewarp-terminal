# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: dd989737ee10e8140ca9ec10f5697e00f2d2eb8c..937c81226ca3f9e77c3e01e055223ebd4f85eaf0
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
| nit | 1 | 0 | 1 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-terminal-layout/widget-measure.cs:140

Violation, constructed. This change makes a borderless Panel honor padding, but its in-repo consumer WidgetMeasure still assumes a borderless panel has none: GetPanelMinWidth returns 1 (line 142) and GetPanelNaturalWidth returns only the content width (line 175). Trigger (constructed): a BorderStyle.None panel as a layout item. A search of the .cs files in the org's master checkouts found none; timewarp-ganda task-wave-plan-table.cs uses BorderStyle.None for tables only. Impact: a regression from this change. The natural width is 2*PaddingHorizontal cells short, so text that fitted on one line now wraps, and at the minimum width the panel draws wider than its box. Targeted command: `dotnet run --file probe.cs` on a temporary runfile outside the worktree, to check this one suspected bug. It drew a borderless panel with content `hello world` and Shrink(0) in a row at width 40, and the text came out on two lines. Fix: compute borderWidth as 0 or 2 in both methods and always add 2*padH, keep the header+6 rule for bordered panels only, and measure Panel.Header and Rule.Title through AnsiStringUtils.SingleLine. Recurrence: a layout-10-widgets test with a borderless panel at its natural width. Wontfix rationale: constructed trigger, recorded once; does not block. Task 097 plans to replace WidgetMeasure but does not name this defect.

### M2 — Severity: nit — Status: open

- Axis: general
- Location: source/timewarp-terminal/widgets/table-widget.layout.cs:242

Opportunity. The single-line rule still has a second copy. FormatCell runs `cellValue.ReplaceLineEndings(" ")` for headers, but every header cell already comes from HeaderCells() -> HeaderText -> AnsiStringUtils.SingleLine. Trigger (produced): every table header render does the replacement twice. Impact: the card asks for one shared helper, and a later change to SingleLine would leave this copy behind. Fix: delete the replacement and start with `string header = cellValue;`. Recurrence: with the copy gone, SingleLine is the only owner of the rule; the existing table header tests cover the behavior.

### M3 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/075-correct-panels-and-rules/work.md

Opportunity. The recorded validation does not cover the layout package, which consumes the changed code. Results list the build, two panel runfiles, one rule runfile and one table runfile. Trigger (produced): WidgetMeasure.RenderLeaf calls Panel.Render, Rule.Render and Table.Render, and no layout test run is recorded. Impact: the record does not show that layouts still draw correctly after the panel render path was rewritten, and M1 sits in exactly that gap. Fix: run and record tests/layout-10-widgets.cs, tests/layout-08-min-width.cs, tests/layout-05-nesting.cs and tests/rendering-01-width-range.cs, or a full ./bin/dev test, under How to validate. Recurrence: a full test run in the record covers every consumer.

## Reviewer summary

Round 1 review of task 075 at 937c812: the change does what the card asks, but one fix pass is needed for two small open findings.

Panel now has one render path where the border adds zero or two cells. Padding, wrapping, truncation and width apply to both forms. The Design region records the borderless header choice: one left-aligned row, clipped, above the vertical padding. Panel headers, rule titles and table headers go through AnsiStringUtils.SingleLine before they are measured and drawn. The implementer's goal restatement matches the task, so there is no misread to record.

Open findings:
- M2 (nit): the table's FormatCell still has its own copy of the line-ending rule, although its input is already a single line.
- M3 (suggestion): the recorded test runs leave out the layout package, which draws panels and depends on their size.

M1 is a real regression from this change, recorded as a wontfix nit. The layout package still measures a borderless panel as if it had no padding. In a layout, "hello world" in a borderless panel now wraps onto two lines, where before it fitted on one. I confirmed the wrap with one targeted probe. I searched the .cs files in the org's master checkouts and found no borderless panel in a layout, so the review rules class the trigger as constructed and non-blocking. If you want it fixed here, the change is small and all in widget-measure.cs. Task 097 plans to replace that file, but its card does not name this defect.

I did not run the build, the test suite or the audit. The probe was a temporary file outside the worktree and has been removed. I added the round 1 review status to work.md and left it unstaged.

## Reviewer detail

fix pass needed for open findings M2, M3
