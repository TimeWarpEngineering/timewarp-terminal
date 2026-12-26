# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 687d72157e789f18463812305a89eacddf7215af..e18957d02b2d0f3a58dc4e8e5ee877052f0bc2be
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: readme.md:306

Opportunity (documentation drift). The three new links to the XML comments are relative (source/timewarp-terminal/widgets/table-widget.cs, column-drop.cs, table-column.cs). Trigger (produced): timewarp-terminal.csproj:11 and :30 pack readme.md as the package readme, and the package does not contain the source tree. Impact: a package reader cannot follow the links, and this change made them the readme's only route to the exact width rules. The readme's other link to a repository file (line 354, documentation/styling.md) already uses an absolute URL. Fix: use https://github.com/TimeWarpEngineering/timewarp-terminal/blob/master/source/timewarp-terminal/widgets/... for all three. Recurrence: a proposed ganda repo audit check that rejects relative links in a packed readme.

### M2 — Severity: suggestion — Status: open

- Location: skills/terminal/SKILL.md:259

Opportunity. The rewritten TableBuilder line removed the whole method list, including methods unrelated to column width: AddColumns, AddRow, Border, BorderColor, HideHeaders, ShowRowSeparators and Build. Trigger (produced): an agent reads the skill to hide a table's header or draw row separators. Impact: HideHeaders and ShowRowSeparators no longer appear in any markdown doc outside kanban, and the linked readme section does not mention them or the table border methods. The PanelBuilder and RuleBuilder lines still list their methods. The card asked to replace stale width text, and these methods were neither stale nor width rules. Fix: keep the readme pointer for column presets and width rules, and restore a short list of the other methods on the same line: .AddColumns(), .AddRow(), .Border(), .BorderColor(), .HideHeaders(), .ShowRowSeparators(), .Build(). Do not bring back the width properties or examples. Recurrence: none proposed.

## Reviewer notes

I read the full diff, the task spec, the implementer's restatement, and the source findings from task 065 (RR-docs-samples-02, with RR-docs-samples-08 merged in).

XML comments: I checked them against table-widget.widths.cs, table-widget.widths.cells.cs and table-widget.layout.cs. These statements match the code: optional columns drop before any column shrinks, and at least one column stays; keys start at natural width; content shrinks toward its floor; text starts at its floor and shares spare cells, with extras going left; keys narrow to one cell before the other columns go below their floors; an empty result is returned when the framing plus one cell per column cannot fit. The MinWidth floor text matches ContentFloor and TextFloor, and the RenderNatural text matches SelectVisibleColumns.

Readme: the role table's wrapping defaults and the example's arguments match the TableBuilder signatures. The drop order, wrapping and line-limit facts removed from the readme are still in the XML comments on ColumnDrop and TableColumn.

Task fit: the card's 'What to do' says the skill points to the readme, while the older finding text says to put the table in the skill. The implementer followed 'What to do', which also matches the RR-docs-samples-08 fix. The restatement carries both lines, so I recorded no misread.

Recorded gates: the build, table tests, layout tests and audit in work.md cover a docs and comments change. I ran no gates.

Conclusion: no bugs. Two suggestions are open: M1 on relative links in the packed readme, and M2 on non-width builder methods lost from the skill.
