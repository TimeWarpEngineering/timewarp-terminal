# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 5778140d0f521fd4841af03f3031a6a37d0c90f8..33bf6912dde3f604c132bfd6bed7a15b35e2e736
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: bug — Status: open

- Location: source/timewarp-terminal/widgets/widget-line-writer.cs:24

Violation. When SupportsColor is false the writer calls AnsiStringUtils.StripAnsiCodes, which removes all CSI, OSC and two-byte escapes, so OSC 8 hyperlinks are removed along with colors. The task and decision 7 of the task 065 RFC ask to remove color codes, and the RR-widgets-15 fix names SGR codes. Trigger (produced): NO_COLOR=1 in an interactive terminal that supports hyperlinks (Windows Terminal, VS Code, Ghostty), running samples/hyperlink-widget.cs, which puts .Link(...) text in a panel (lines 63-65) and a table cell (line 77). TerminalCapabilities evaluates SupportsHyperlinks independently of NO_COLOR, so SupportsColor is false while SupportsHyperlinks is true. Impact: links that worked before this change become plain text, and a URL behind display text such as 'Website' is lost from the output. terminal.WriteLink still emits the link on the same terminal, so the two paths disagree. Fix: when color is unsupported and terminal.SupportsHyperlinks is true, remove only SGR sequences (CSI ending in 'm') and keep OSC 8; when hyperlinks are also unsupported, keep the full strip so redirected output has no escapes. State this in the Design region. Recurrence: add a test with SupportsColor=false and SupportsHyperlinks=true that writes a table or panel with a colored link and asserts the OSC 8 sequence stays and no SGR code remains, plus a case with both false that asserts no escape character. Found by reading the code; no command was run.

### M2 — Severity: suggestion — Status: open

- Location: skills/terminal/SKILL.md:311

Opportunity, documentation drift. The shipped skill says embedded ANSI from string extensions and BorderColor does not self-gate and tells callers to check SupportsColor themselves. Lines 173-175 also say embedded ANSI such as .Green() is the caller's responsibility, with no exception for widgets. Trigger (produced): an agent or developer follows the skill when writing a table, panel, rule or layout. Impact: they add SupportsColor checks that this change makes unnecessary. Fix: edit both passages to say widget writes (WriteTable, WritePanel, WriteRule, WriteLayout) remove embedded colors when SupportsColor is false, while Render() output and plain Write/WriteLine calls with .Green() text stay the caller's responsibility. Recurrence: none proposed; this is prose that a check cannot enforce.

## Reviewer notes

Reviewed the product diff (widget-line-writer.cs, terminal-rule-extensions.cs, the new test file), every WidgetLineWriter caller, AnsiStringUtils.StripAnsiCodes, TerminalCapabilities, the hyperlink extensions, the samples, the shipped skill, styling.md, and decision 7 with RR-widgets-15 in task 065. All four widget write paths (table, panel, rule, layout) use the shared writer, Render() is untouched, and color-capable output keeps its earlier behavior. The new test covers a table with a colored header and cell, a panel and a rule for redirected, NO_COLOR and color-capable destinations, and compares against the full rendered text. It never sets SupportsHyperlinks, so it misses M1: the strip is wider than color and removes OSC 8 links on terminals that support them. M2 is drift in the shipped skill caused by this change. The Goal restatement matches the task, with no misread. The recorded results cover the build, the new test file and the audit; they do not mention a full test run, which is left to CI. The existing plain-output tests for layout and static widgets (layout-09, terminal-static-06) set SupportsColor to false, and I saw no conflict with the new behavior from reading the layout-09 case.
