# Delete the format overloads and FormatProvider

## Description

`Terminal.Write("{0}", x)` and its variants are 12 overloads, plus a format provider that every test context has to restore. Nobody calls them. Callers use interpolated strings.

## Depends on

- 083

## Evidence

RR-core-io-06 in `repo-review/disposition.md` of task 065.

## Checklist

- [x] Search our repositories again for calls with format arguments, and for `FormatProvider`.
- [x] Delete the overloads, the property and the state behind them, with their tests.
- [x] Correct the Design region of `terminal-static.cs`, which promises a drop-in replacement for `System.Console`.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Decision 5 of the repository review in task 065. Steven asked on 2026-12-26 to take the suggestions of the reviews. The options and reasons are in `rfc/rfc.md` there.
