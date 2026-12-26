# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: dd989737ee10e8140ca9ec10f5697e00f2d2eb8c..937c81226ca3f9e77c3e01e055223ebd4f85eaf0
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-terminal-layout/widget-measure.cs:140

Violation, constructed. This change makes a borderless Panel honor padding, but its in-repo consumer WidgetMeasure still assumes a borderless panel has none: GetPanelMinWidth returns 1 (line 142) and GetPanelNaturalWidth returns only the content width (line 175). Trigger (constructed): a BorderStyle.None panel as a layout item. A search of the .cs files in the org's master checkouts found none; timewarp-ganda task-wave-plan-table.cs uses BorderStyle.None for tables only. Impact: a regression from this change. The natural width is 2*PaddingHorizontal cells short, so text that fitted on one line now wraps, and at the minimum width the panel draws wider than its box. Targeted command: `dotnet run --file probe.cs` on a temporary runfile outside the worktree, to check this one suspected bug. It drew a borderless panel with content `hello world` and Shrink(0) in a row at width 40, and the text came out on two lines. Fix: compute borderWidth as 0 or 2 in both methods and always add 2*padH, keep the header+6 rule for bordered panels only, and measure Panel.Header and Rule.Title through AnsiStringUtils.SingleLine. Recurrence: a layout-10-widgets test with a borderless panel at its natural width. Wontfix rationale: constructed trigger, recorded once; does not block. Task 097 plans to replace WidgetMeasure but does not name this defect.

### M2 — Severity: nit — Status: open

- Location: source/timewarp-terminal/widgets/table-widget.layout.cs:242

Opportunity. The single-line rule still has a second copy. FormatCell runs `cellValue.ReplaceLineEndings(" ")` for headers, but every header cell already comes from HeaderCells() -> HeaderText -> AnsiStringUtils.SingleLine. Trigger (produced): every table header render does the replacement twice. Impact: the card asks for one shared helper, and a later change to SingleLine would leave this copy behind. Fix: delete the replacement and start with `string header = cellValue;`. Recurrence: with the copy gone, SingleLine is the only owner of the rule; the existing table header tests cover the behavior.

### M3 — Severity: suggestion — Status: open

- Location: kanban/in-progress/075-correct-panels-and-rules/work.md

Opportunity. The recorded validation does not cover the layout package, which consumes the changed code. Results list the build, two panel runfiles, one rule runfile and one table runfile. Trigger (produced): WidgetMeasure.RenderLeaf calls Panel.Render, Rule.Render and Table.Render, and no layout test run is recorded. Impact: the record does not show that layouts still draw correctly after the panel render path was rewritten, and M1 sits in exactly that gap. Fix: run and record tests/layout-10-widgets.cs, tests/layout-08-min-width.cs, tests/layout-05-nesting.cs and tests/rendering-01-width-range.cs, or a full ./bin/dev test, under How to validate. Recurrence: a full test run in the record covers every consumer.

## Reviewer notes

Reviewed the full product diff against the card and the goal restatement: panel-widget.cs, rule-widget.cs, ansi-string-utils.cs, table-widget.layout.cs and the two changed test files. Also read the code the change reaches: the layout package's widget-measure.cs and layout-engine.cs, and org uses of BorderStyle.None.

Correctness: the single Panel render path keeps the bordered output the same. The width floor, content width, truncation and padding are right for border widths 0 and 2. BorderColor is ignored without a border. A header made only of line breaks becomes spaces and is measured the same way it is drawn. Rule uses the flattened title in the centered, colored and title-only forms. An empty borderless panel now draws one blank padded row instead of nothing, which matches the bordered form and is tested.

Tests: the assertions changed for borderless panels reflect the contract change the card asks for, so they do not weaken a check. New tests cover the borderless header, padding, wrapping, truncation, the one-column floor and mixed line endings.

Intent: the Design region records the borderless header choice, as the card required.

Conclusion: the card's two items are met. The layout package's measurement was not updated with the new borderless padding (M1, constructed trigger, wontfix). One duplicate of the single-line rule remains (M2, open). The recorded test runs omit the layout consumer (M3, open).
