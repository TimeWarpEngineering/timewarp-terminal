# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 687d72157e789f18463812305a89eacddf7215af..e18957d02b2d0f3a58dc4e8e5ee877052f0bc2be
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
- Location: readme.md:306

Opportunity (documentation drift). The three new links to the XML comments are relative (source/timewarp-terminal/widgets/table-widget.cs, column-drop.cs, table-column.cs). Trigger (produced): timewarp-terminal.csproj:11 and :30 pack readme.md as the package readme, and the package does not contain the source tree. Impact: a package reader cannot follow the links, and this change made them the readme's only route to the exact width rules. The readme's other link to a repository file (line 354, documentation/styling.md) already uses an absolute URL. Fix: use https://github.com/TimeWarpEngineering/timewarp-terminal/blob/master/source/timewarp-terminal/widgets/... for all three. Recurrence: a proposed ganda repo audit check that rejects relative links in a packed readme.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: skills/terminal/SKILL.md:259

Opportunity. The rewritten TableBuilder line removed the whole method list, including methods unrelated to column width: AddColumns, AddRow, Border, BorderColor, HideHeaders, ShowRowSeparators and Build. Trigger (produced): an agent reads the skill to hide a table's header or draw row separators. Impact: HideHeaders and ShowRowSeparators no longer appear in any markdown doc outside kanban, and the linked readme section does not mention them or the table border methods. The PanelBuilder and RuleBuilder lines still list their methods. The card asked to replace stale width text, and these methods were neither stale nor width rules. Fix: keep the readme pointer for column presets and width rules, and restore a short list of the other methods on the same line: .AddColumns(), .AddRow(), .Border(), .BorderColor(), .HideHeaders(), .ShowRowSeparators(), .Build(). Do not bring back the width properties or examples. Recurrence: none proposed.

## Reviewer summary

I reviewed the task 089 change at e18957d. It meets the goal: the exact width rules now sit in the XML comments, the readme keeps one role table and one example, and the skill points there. I compared the new comments on Table.Render, Table.RenderNatural and TableColumn.MinWidth with the column-width code, and they are accurate. The change touches only docs and comments, so rendering is unchanged.

Two suggestions are open:
- M1: the readme's three new source links are relative. The readme is also packed into the NuGet package, where those links have no repository to resolve against.
- M2: the skill's table line lost builder methods that have nothing to do with width. HideHeaders and ShowRowSeparators no longer appear in any markdown doc outside kanban.

The implementer's record covers the change: a clean build, the table and layout tests, and a passing audit. I did not rerun any of those. A trial merge with master, which is 9 commits ahead, reported no conflicts. I added the review status to Results in work.md.

## Reviewer detail

fix pass needed for open findings M1, M2
