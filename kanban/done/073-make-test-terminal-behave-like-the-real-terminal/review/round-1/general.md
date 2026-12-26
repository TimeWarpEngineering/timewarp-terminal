# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: fba32f1f42db954a78ca4bda305e7de85061302a..e74a50751efad2ff83ea83d75cef73e3cf315ea4
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-terminal/test-terminal.cs:252

Violation, constructed. ReadLine appends KeyChar for every queued key except Enter. The .NET 11.0.1 Unix reader (System.IO.StdInReader.ReadLineCore, read with ilspycmd to check this one suspected difference) removes the last character on Backspace, skips keys whose KeyChar is '\0', clears the line on Clear, and ends input on Ctrl+D. Trigger (constructed): QueueKeys("ab"), QueueKey(Backspace) or QueueArrow(LeftArrow), QueueKey(Enter), then ReadLine(). Impact: the result holds '\b' or '\0', and Ctrl+D returns "\u0004" instead of null. A search of the org master checkouts found no test that queues such keys and then calls ReadLine; nuru's key tests go through ReadKey. Fix: in the loop, shorten the builder on Backspace, skip '\0', and stop on '\u0004', returning null when the line is empty. Recurrence: a rich-input test for each key. Rationale for wontfix: constructed trigger, recorded once; does not block.

### M2 — Severity: nit — Status: wontfix

- Location: readme.md:249

Opportunity, documentation drift. The readme example says ReadLine consumes the constructor input and ReadKey consumes queued keystrokes, and the QueueKey summary (source/timewarp-terminal/test-terminal.input.cs:16) says it queues for the next ReadKey call. Trigger (produced): a reader looking for how to script ReadLine with QueueLine. Impact: the new ReadLine behavior is not described there. Fix: say that Read, ReadLine and ReadKey take queued keys first, then the constructor input. Recurrence: none proposed; this is prose. Rationale for wontfix: the text is incomplete, not wrong; it already left out Read, and the card limits changes to what it names.

## Reviewer notes

Reviewed the full diff against origin/master, the restated goal, task 065's evidence and disposition for RR-core-io-03, 04 and 14, and the recorded results. ReadLine: traced the empty queue, partial line, blank line, CRLF and end-of-input paths, and all return the expected value. Colors: the start and reset values match the -1 that task 065 established for Unix, and the IOException fallback described in the docs matches timewarp-terminal.cs. Cleanup: ReadKey always queues Enter before it dequeues, so removing the fallback branch is safe. The UnsafeAccessor signature matches the internal ConsoleCancelEventArgs(ConsoleSpecialKey) constructor in .NET 11.0.1, and simulation without a handler still does nothing. The changed color assertions follow the contract change the card asks for, so they do not weaken the tests. Consumers: a search of the org master checkouts found no code that relies on the old gray and black defaults or on ReadLine ignoring queued keys. The recorded results cover the four affected test files but not a full test run, which is left to CI. Two nits were recorded as wontfix. No open findings.
