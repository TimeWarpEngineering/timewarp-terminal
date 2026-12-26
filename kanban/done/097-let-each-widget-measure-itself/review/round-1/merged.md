# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 5611a209ded0f34320795d4549560606620f1a3d..793c27c598d0ee165ec61f38eefdd7ad57452f7c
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
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: suggestion — Status: open

- Axis: general
- Location: source/timewarp-terminal/layout/layout.cs:9

Opportunity. The Design region says keeping Layout in this assembly "lets layouts reuse internal widget measurements". This change made that false. Trigger (produced): read the region at HEAD; WidgetMeasure and the internal Table.MeasureNaturalWidth are deleted, and the engine measures through the public IWidget contract. Impact: a Design region is an intent source, so a later reader is given a coupling that no longer exists. The deleted widget-measure.cs Design also held the reason minimum widths exist (they stop a flex-shrunk item collapsing silently), and that reason is now recorded nowhere in source. Fix: reword the layout.cs Design to say layouts measure widgets through IWidget, and add a short Design region to i-widget.cs that says why MinWidth is a floor and why RenderExact ignores the widget's own Width. Recurrence: none by tool; this is judgment about prose in a region.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: kanban/in-progress/097-let-each-widget-measure-itself/work.md

Opportunity. The recorded validation does not cover the whole change. Trigger (produced): "How to validate" lists the build, tests/rendering-01-width-range.cs (10 tests) and the audit. The change also rewrites the layout engine, the layout builder overloads, Panel.Render, Rule.Render and the panel natural width. Those are covered by tests/layout-01 to layout-10, panel-widget-01 to 03, rule-widget-01 and 02, terminal-static-05-widgets and the table-widget files, and no result is recorded for any of them. The host verify node ran only the audit. Impact: a regression in existing layout, panel or rule behavior would first show in CI. Fix: run those test files (or ./bin/dev test) and record the commands and pass counts under "How to validate". The reviewer did not run them, as the recorded-gates rule requires. Recurrence: CI runs the dev-cli workflow on the pull request.

## Reviewer summary

Round 1 review of task 097 at 793c27c (base 88b56eb). I found no behavior bug. Two suggestions are open, so this goes to a fix pass.

Panel, Table, Rule and an internal TextWidget now implement a small public IWidget contract: minimum width, natural width, optional explicit width, and a render at an exact width. The leaf kind enum, its payloads and WidgetMeasure are deleted, and the overloads for built widgets collapse into one. All seven checklist items match the code. The implementer's goal restatement matches the task, so I recorded no misread.

I ran one targeted command. The larger minimum widths for tables and borderless panels made me suspect that nested columns could overlap on a narrow terminal and make LayoutCanvas throw. A throwaway runfile in a scratch copy under /tmp rendered seven layouts at widths 1 to 120, at both the base commit and HEAD. Nothing threw at either commit, so the suspicion is ruled out. The scratch copy is removed and product files are untouched. I did not run the build, the test suite or the audit.

Open items: M1, the Design region in layout.cs still gives the old reason (internal widget measurements). M2, the recorded results name only one test file, although the change also rewrites code covered by the layout, panel, rule and table test files.

## Reviewer detail

fix pass needed for open findings M1 M2
