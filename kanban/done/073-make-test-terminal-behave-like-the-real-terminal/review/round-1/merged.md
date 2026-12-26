# Review round 1 — merged

Written by the host from review/round-1/verdict.json.

- Scope reviewed: fba32f1f42db954a78ca4bda305e7de85061302a..e74a50751efad2ff83ea83d75cef73e3cf315ea4
- Round: 1
- Axis: merged
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done
- Sources: general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 0 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 2 |

## Issues


### M1 — Severity: nit — Status: wontfix

- Axis: general
- Location: source/timewarp-terminal/test-terminal.cs:252

Violation, constructed. ReadLine appends KeyChar for every queued key except Enter. The .NET 11.0.1 Unix reader (System.IO.StdInReader.ReadLineCore, read with ilspycmd to check this one suspected difference) removes the last character on Backspace, skips keys whose KeyChar is '\0', clears the line on Clear, and ends input on Ctrl+D. Trigger (constructed): QueueKeys("ab"), QueueKey(Backspace) or QueueArrow(LeftArrow), QueueKey(Enter), then ReadLine(). Impact: the result holds '\b' or '\0', and Ctrl+D returns "\u0004" instead of null. A search of the org master checkouts found no test that queues such keys and then calls ReadLine; nuru's key tests go through ReadKey. Fix: in the loop, shorten the builder on Backspace, skip '\0', and stop on '\u0004', returning null when the line is empty. Recurrence: a rich-input test for each key. Rationale for wontfix: constructed trigger, recorded once; does not block.

### M2 — Severity: nit — Status: wontfix

- Axis: general
- Location: readme.md:249

Opportunity, documentation drift. The readme example says ReadLine consumes the constructor input and ReadKey consumes queued keystrokes, and the QueueKey summary (source/timewarp-terminal/test-terminal.input.cs:16) says it queues for the next ReadKey call. Trigger (produced): a reader looking for how to script ReadLine with QueueLine. Impact: the new ReadLine behavior is not described there. Fix: say that Read, ReadLine and ReadKey take queued keys first, then the constructor input. Recurrence: none proposed; this is prose. Rationale for wontfix: the text is incomplete, not wrong; it already left out Read, and the card limits changes to what it names.

## Reviewer summary

I reviewed the task 073 change at e74a507 and found no blocking problems. All three items are done, and the implementer's restated goal matches the task.

- **ReadLine:** it now takes queued keys up to Enter, then falls back to the input reader. The new tests cover both cases from the original finding.
- **Colors:** TestTerminal starts and resets to -1, and the ITerminal and Terminal docs now describe -1 as unknown on Unix.
- **Dead code:** the redundant cursor reads, the unreachable ReadKey branch and the reflection in SimulateCancelKeyPress are gone. The constructor that the new accessor calls exists in the installed .NET 11.0.1 runtime.

I recorded two nits as wontfix, so the disposition is accepted-exceptions:
- **M1:** queued Backspace, arrow and Ctrl+D keys are added to the ReadLine result as raw characters, while the real Unix reader edits, skips or ends the line. I found no org test that queues such keys and then calls ReadLine.
- **M2:** the readme example and the QueueKey doc comment still mention only ReadKey for queued keys.

I did not run a build, tests or an audit. The recorded results show a clean build, 45 passing tests across the four affected test files, and an audit with zero failures and two warnings. They do not include a full test run, so CI needs to cover that. To check the real console behavior, I decompiled the .NET 11.0.1 console reader and searched the org's master checkouts for code that uses these members.

I added the review disposition to work.md and left it unstaged for the host.
