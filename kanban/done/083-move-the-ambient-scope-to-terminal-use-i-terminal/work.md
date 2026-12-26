## Goal (implementer restatement)

- RR-core-io-08: Move the ambient scope from the test double to Terminal (includes an evidence gap).
- Move the ambient scope to `Terminal.Use(ITerminal)`.
- Delete both `Resolve` overloads.
- Reduce `TestTerminalContext` to that call, or delete it.
- Write "production types do not name test types" into the Design region of `terminal-static.cs`, with a test.
- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

2026-12-27 · Task 083 implementer in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T19:15:16Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session b9f1a3e9-6c27-4355-823d-a716fb46d52f, max-turns 120, artifacts verdict.json — 2026-12-26T19:17:16Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T19:18:58Z

## Review

- Round 1: Blocked — open M1
- Round 2: Done
## Notes

Confirmed the facade reads the test context for instance and formatting, the context snapshots facade state, and test disposal pops the context. Neither Resolve overload has a repository caller.

The scope owns restoration. Disposing a terminal only releases its resources. The original Use helper forwards to Terminal.Use so existing scoped callers continue to work. Callers of SetCurrent, ClearCurrent, Current, HasValue, Terminal or Resolve must migrate to scoped use and Terminal.Instance. A first build flagged CA2213 on the parent scope field. Passing the borrowed parent into the constructor preserves independent disposal.

Round 1 M1 updated all four references in the terminal skill. The review also identified two downstream Resolve calls in timewarp-ganda that need migration before its next Terminal package update.

## Results

Terminal.Use accepts any ITerminal and restores the previous terminal and formatting when its async scope ends. TestTerminalContext retains only the Use forwarding method. The terminal skill now demonstrates Terminal.Use for parallel tests. The facade documents the production dependency rule, and a source test checks both packages for test type names.

### Review disposition

Clean after 2 rounds (effort 1 in round 2, roster general). Final counts: 0 open, 1 fixed (M1, suggestion), 0 wontfix. Records are in `review/review-framework.md`, `review/round-1/` and `review/round-2/`.

### How to validate

- Smoke — `./bin/dev build` passed with zero warnings and errors.
- Smoke — `dotnet run --file tests/test-terminal-context-01-integration.cs` passed all 8 tests during implementation. The documentation fix touched no tests and M1 named none.
- Smoke — checked that all four scoping references in `skills/terminal/SKILL.md` use `Terminal.Use` and that Static Terminal Testing names `ITerminal`.
- Expect — a nested production terminal survives an await, scoped formatting restores on exit, parallel writes remain separate, and production sources contain no Test-prefixed type names.
- `ganda repo audit --fix` passed 47 checks with zero failures. The written-paths advisory concerns an existing workspace comparison and .editorconfig outside this card.
