# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 5778140d0f521fd4841af03f3031a6a37d0c90f8..33bf6912dde3f604c132bfd6bed7a15b35e2e736
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 1 | 0 | 0 |
| suggestion | 1 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues


### M1 — Severity: bug — Status: open

- Axis: general
- Location: source/timewarp-terminal/widgets/widget-line-writer.cs:24

Violation. When SupportsColor is false the writer calls AnsiStringUtils.StripAnsiCodes, which removes all CSI, OSC and two-byte escapes, so OSC 8 hyperlinks are removed along with colors. The task and decision 7 of the task 065 RFC ask to remove color codes, and the RR-widgets-15 fix names SGR codes. Trigger (produced): NO_COLOR=1 in an interactive terminal that supports hyperlinks (Windows Terminal, VS Code, Ghostty), running samples/hyperlink-widget.cs, which puts .Link(...) text in a panel (lines 63-65) and a table cell (line 77). TerminalCapabilities evaluates SupportsHyperlinks independently of NO_COLOR, so SupportsColor is false while SupportsHyperlinks is true. Impact: links that worked before this change become plain text, and a URL behind display text such as 'Website' is lost from the output. terminal.WriteLink still emits the link on the same terminal, so the two paths disagree. Fix: when color is unsupported and terminal.SupportsHyperlinks is true, remove only SGR sequences (CSI ending in 'm') and keep OSC 8; when hyperlinks are also unsupported, keep the full strip so redirected output has no escapes. State this in the Design region. Recurrence: add a test with SupportsColor=false and SupportsHyperlinks=true that writes a table or panel with a colored link and asserts the OSC 8 sequence stays and no SGR code remains, plus a case with both false that asserts no escape character. Found by reading the code; no command was run.

### M2 — Severity: suggestion — Status: open

- Axis: general
- Location: skills/terminal/SKILL.md:311

Opportunity, documentation drift. The shipped skill says embedded ANSI from string extensions and BorderColor does not self-gate and tells callers to check SupportsColor themselves. Lines 173-175 also say embedded ANSI such as .Green() is the caller's responsibility, with no exception for widgets. Trigger (produced): an agent or developer follows the skill when writing a table, panel, rule or layout. Impact: they add SupportsColor checks that this change makes unnecessary. Fix: edit both passages to say widget writes (WriteTable, WritePanel, WriteRule, WriteLayout) remove embedded colors when SupportsColor is false, while Render() output and plain Write/WriteLine calls with .Green() text stay the caller's responsibility. Recurrence: none proposed; this is prose that a check cannot enforce.

## Reviewer summary

Round 1 review of task 101 at 33bf691: two findings are open, so this needs a fix pass.

The change does the main job. Table, panel, rule and layout writes all go through WidgetLineWriter, which removes escape codes when SupportsColor is false. WriteRule used to bypass that writer and no longer does. Render() is unchanged, and the Design region states the rule. The implementer's restatement matches the task, so I recorded no misread.

M1 (bug): the writer removes every escape sequence, not only color codes. On a terminal that supports hyperlinks, setting NO_COLOR now also removes clickable links from widgets, and their URLs are lost from the output. Redirected output is not affected, because hyperlinks are unsupported there anyway.

M2 (suggestion): the shipped skill file still tells callers that BorderColor and styled cells are not gated in widget writes. That is now wrong.

I read the code, the tests and the recorded results, and ran no build, test or audit. The recorded results list a passing build, the new test file passing its three scenarios, and a passing audit. They do not list a full test run, so CI has to cover the existing widget and layout tests. No disposition is written yet because findings are open.

## Reviewer detail

fix pass needed for open findings M1, M2
