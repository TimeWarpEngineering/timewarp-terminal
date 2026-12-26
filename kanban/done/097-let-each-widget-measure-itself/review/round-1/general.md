# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 5611a209ded0f34320795d4549560606620f1a3d..793c27c598d0ee165ec61f38eefdd7ad57452f7c
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-terminal/layout/layout.cs:9

Opportunity. The Design region says keeping Layout in this assembly "lets layouts reuse internal widget measurements". This change made that false. Trigger (produced): read the region at HEAD; WidgetMeasure and the internal Table.MeasureNaturalWidth are deleted, and the engine measures through the public IWidget contract. Impact: a Design region is an intent source, so a later reader is given a coupling that no longer exists. The deleted widget-measure.cs Design also held the reason minimum widths exist (they stop a flex-shrunk item collapsing silently), and that reason is now recorded nowhere in source. Fix: reword the layout.cs Design to say layouts measure widgets through IWidget, and add a short Design region to i-widget.cs that says why MinWidth is a floor and why RenderExact ignores the widget's own Width. Recurrence: none by tool; this is judgment about prose in a region.

### M2 — Severity: suggestion — Status: open

- Location: kanban/in-progress/097-let-each-widget-measure-itself/work.md

Opportunity. The recorded validation does not cover the whole change. Trigger (produced): "How to validate" lists the build, tests/rendering-01-width-range.cs (10 tests) and the audit. The change also rewrites the layout engine, the layout builder overloads, Panel.Render, Rule.Render and the panel natural width. Those are covered by tests/layout-01 to layout-10, panel-widget-01 to 03, rule-widget-01 and 02, terminal-static-05-widgets and the table-widget files, and no result is recorded for any of them. The host verify node ran only the audit. Impact: a regression in existing layout, panel or rule behavior would first show in CI. Fix: run those test files (or ./bin/dev test) and record the commands and pass counts under "How to validate". The reviewer did not run them, as the recorded-gates rule requires. Recurrence: CI runs the dev-cli workflow on the pull request.

## Reviewer notes

Reviewed the full diff 88b56eb..793c27c, the resulting source files, the new and changed tests, the readme, the terminal skill, and the task and work records.

RR-layout-07: IWidget replaces the leaf enum, payloads and WidgetMeasure. Pass 1 nodes are keyed by LayoutChild, a reference type, so one widget placed twice gets separate nodes, and a test covers this. No remaining reference to the deleted types was found. Replacing the concrete Item overloads is an intentional break and is not a finding.

RR-layout-03: the engine calls RenderExact with the solved width, so a widget's own Width no longer overrides its box. RenderExact throws below MinWidth. The engine sets that minimum on each node, and cell rounding cannot take an item below an integer minimum, so I found no path from the engine to that exception.

RR-layout-04: Table.MinWidth counts the columns that cannot drop, or one if all can, plus their overhead. This agrees with SelectVisibleColumns and the fit check in CalculateColumnWidths. The existing random table test now asserts the exact threshold, which is stricter than before.

RR-layout-05: text measures whole graphemes, so a heart with U+FE0F gets two cells.

RR-layout-12: the readme states the panel, table and text minimums correctly.

RR-core-io-13: the attribute is internal, and the false public-contract reasons are gone from the internal layout members. The three left in the layout folder are on public parameters. The remaining InternalsVisibleTo is for the test assembly only.

RR-x-02: exact-width and every-item-draws rules were added over widths 1 to 64.

Panel.Render and Rule.Render keep their earlier width rules. Borderless panels now count padding in both widths, which corrects the old measurement.

Targeted command: `dotnet run --file samples/probe-nested.cs` in scratch copies of the base commit and HEAD, with analyzers off for the probe. Reason: to check whether the larger minimums make nested columns overlap and throw. No layout threw at any width from 1 to 120 at either commit.

Conclusion: the behavior is sound. Two suggestions are open, one on a stale Design region and one on thin recorded test evidence.
