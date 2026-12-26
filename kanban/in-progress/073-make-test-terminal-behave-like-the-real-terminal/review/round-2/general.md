# Review round 2 — general

Written by the host from review/round-2/verdict.json.

- Scope reviewed: fba32f1f42db954a78ca4bda305e7de85061302a..bd5957a53f3c9cd031c3f44549a12c9b49ff3e01
- Round: 2
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Done

## Findings


### M1 — Severity: nit — Status: wontfix

- Location: source/timewarp-terminal/test-terminal.cs:252

Violation, constructed. ReadLine appends KeyChar for every queued key except Enter. The .NET 11.0.1 Unix reader removes the last character on Backspace, skips keys whose KeyChar is '\0', clears the line on Clear, and ends input on Ctrl+D. Trigger (constructed): QueueKeys("ab"), QueueKey(Backspace) or QueueArrow(LeftArrow), QueueKey(Enter), then ReadLine(). Impact: the result holds '\b' or '\0', and Ctrl+D returns "\u0004" instead of null. Round 1 found no org test that queues such keys and then calls ReadLine. Fix: in the loop, shorten the builder on Backspace, skip '\0', and stop on '\u0004', returning null when the line is empty. Recurrence: a rich-input test for each key. Rationale for wontfix: constructed trigger, recorded once; does not block. Round 2: the fix delta does not touch this code, so the status is unchanged.

### M2 — Severity: nit — Status: wontfix

- Location: readme.md:249

Opportunity, documentation drift. The readme example says ReadLine consumes the constructor input and ReadKey consumes queued keystrokes, and the QueueKey summary (source/timewarp-terminal/test-terminal.input.cs:16) says it queues for the next ReadKey call. Trigger (produced): a reader looking for how to script ReadLine with QueueLine. Impact: the new ReadLine behavior is not described there. Fix: say that Read, ReadLine and ReadKey take queued keys first, then the constructor input. Recurrence: none proposed; this is prose. Rationale for wontfix: the text is incomplete, not wrong; it already left out Read, and the card limits changes to what it names. Round 2: the fix delta does not touch this text, so the status is unchanged.

## Reviewer notes

Reviewed the delta from e74a507 to bd5957a. The only product change is two lines of XML remarks in source/timewarp-terminal/iterminal.cs; the rest is kitchen files. The log of CI run 52014373482 shows 510 of 511 tests passing, with the one failure in TestTerminalContextIntegration, whose Should_keep_test_type_names_out_of_production_sources test rejects any name matching \bTest[A-Z]\w* in non-test source files. Removing the two TestTerminal references fixes the cause, and the test was not weakened or edited. Targeted check: a grep of source/ with that same pattern and the same file exclusions, run to rule out a second offending file, returned no matches. The remaining remarks still describe the Unix -1 start and reset values and the IOException fallback correctly. The implementer's restated goal still matches the task, so there is no misread to record. The recorded results cover the fix with a build, the affected test file and an audit, but no full test run, which is left to CI. The pushed PR head 9a17c4c conflicts with master in this task's work.md only and has no CI checks reported; a trial merge of the local head bd5957a with origin/master was clean. That is a push and CI step for the host, not a defect in the change. No new findings; M1 and M2 carry forward as wontfix.
