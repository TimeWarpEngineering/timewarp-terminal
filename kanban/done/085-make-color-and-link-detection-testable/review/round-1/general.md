# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 3576ea8be71a36f987d8323eff5abb94b65f0534..0af6854e5ccdc972afd1eb9ae29e4fafbba7462e
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: source/timewarp-terminal/iterminal.cs:227

Opportunity (documentation drift caused by this change). The public remarks on ITerminal.SupportsHyperlinks list the terminals that detection recognizes: Windows Terminal, iTerm2, VS Code terminal, Hyper, Konsole, and GNOME Terminal 3.26+. The change adds Ghostty in terminal-capabilities.cs:31 but leaves this list as it was. Trigger (produced): a package consumer reads the IntelliSense for SupportsHyperlinks after this change. Impact: the shipped API documentation omits a terminal the default implementation now reports as supported, and this list matched the detection rules exactly before the change. Fix: add Ghostty to the sentence at iterminal.cs:227-228. Recurrence: none worth building for one sentence; the detection list now has a single owner in TerminalCapabilities.

## Reviewer notes

Reviewed the source, project and test diff, the callers of the three capability properties, the public documentation on ITerminal, the test runner and coverage settings, and the original RR-core-io-12 evidence.

Correctness: every former branch maps to the new expressions. An empty NO_COLOR still leaves color on, TERM=dumb is still an ordinal comparison, WT_SESSION and KONSOLE_VERSION still count when merely present, and VTE_VERSION still needs an integer of at least 5000. Redirected stdout still short-circuits color and links. Redirected stdin affects only IsInteractive. The adapter in TimeWarpTerminal passes the input and output flags in the right order and reads live process state on each call, as before.

Tests: the table asserts all three capabilities per row and covers each recognized terminal, the unknown terminal, the VTE boundary, and the redirect combinations. The removed tests either compared a property with a copy of its own expression or passed whenever stdout was redirected, so replacing them strengthens the check. The thin wiring from the real console into the new type has no test of its own; it is one line and was checked by reading.

Build wiring: only this runfile takes the TimeWarp.Terminal.Tests assembly name, so the new InternalsVisibleTo entry is narrow. The coverage filter does not match that assembly.

Ghostty: its configuration reference confirms OSC 8 support, which meets the card's condition.

Scope: the change stays within the card. The one gap is the public terminal list that was not updated (M1).
