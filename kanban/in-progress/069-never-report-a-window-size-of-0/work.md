## Goal (implementer restatement)

- Never report a window size of 0.
- RR-core-io-02: WindowWidth can be 0 where the contract promises 80.
- Apply the 80 and 24 fallback once in `TimeWarpTerminal`, through a small helper with its own test.
- Delete the guard in `WriteTable`, and replace the `TestTerminal` test of that guard.
- Correct the remarks in `iterminal.cs`.
- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

Confirmed the getters pass zero through, the table guard and its four-overload test remain, and the interface remarks still conflate redirection with unavailable dimensions.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T18:17:32Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session ac31532b-6f7d-4207-834f-564d3fa31f57, max-turns 80, artifacts verdict.json — 2026-12-26T18:18:52Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T18:20:56Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T21:08:26Z

- Merged origin/master at 32f0a4b0b into the task branch. Kept the newer session record, retained the Grow documentation without Expand, and capitalized the two fallback constants to satisfy IDE1006.
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T21:12:10Z
- Conflict: verify found origin/master (32f0a4b0b) conflicting in source/timewarp-terminal/widgets/terminal-table-extensions.cs; implement merges that commit and resolves (try 1 of 2) — 2026-12-26T21:08:31Z

## Results

TimeWarpTerminal now substitutes 80 columns or 24 rows when the console reports a nonpositive dimension, preserving positive sizes and the existing I/O exception defaults. WriteTable uses the reported width directly and keeps natural sizing for redirected output. The interface remarks explain when redirection still allows a window measurement and how Unix reports buffer sizes. The README no longer attributes the fallback to WriteTable.

### Review disposition

Clean after two rounds by the general reviewer (effort 1, then effort 3 because the diff budget counted the master merge). Final counts: 0 open, 1 fixed (M1, suggestion), 0 wontfix. Round 2 covered the README fix and the conflict resolution in the master merge and raised no new findings. Records are in `review/review-framework.md`, `review/round-1/` and `review/round-2/`.

### How to validate

- Smoke — Run the three test files below with TERM unset.
- Expect — Zero and negative dimensions use the corresponding fallback. Positive dimensions including 1 survive unchanged. All four WriteTable overloads match explicit rendering at 40, 80 and 120 columns. Redirected output retains natural width.
- `./bin/dev build` passed with zero warnings and errors on the implementation, M1 fix and resumed passes, including the merge with master.
- `env -u TERM dotnet run --file tests/terminal-window-buffer-geometry.cs` passed 10/10 after correcting TWA0023 identifier names and again after the merge.
- `env -u TERM dotnet run --file tests/table-widget-10-column-roles.cs` passed 10/10 on the original passes and after the merge.
- `env -u TERM dotnet run --file tests/table-widget-09-natural-width.cs` passed 6/6 after the merge.
- `ganda repo audit --fix` passed 46 checks with zero failures and two notices covering the live task 068 kitchen and two unmatched written paths. The M1 and resumed passes each had 47 checks pass, zero failures and one warning for two unmatched written paths. After the merge, 46 checks passed with zero failures and two notices covering the live task 068 kitchen and one unmatched path.

## Review

- Round 1: Blocked — open M1
- M1 addressed by removing the obsolete WriteTable fallback paragraph from readme.md. The interface remarks document the fallback.
- On resume, confirmed that the remote task branch contains c09ca84 and the obsolete paragraph is absent. The repository visibility query now returns isPrivate=false.
- Round 2: Done
