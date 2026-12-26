## Session

- Implementation: 01a2b3b5-7d5f-79c3-9b1c-95ca75711dac (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T19:01:04Z
- Review oracle: round 1, effort 2, roster general, reviewed 0a49e0a3c3333d86e0a33839e104dda8dcfcc653 (2026-12-27)
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session af86c2f3-002b-43e9-8baf-a05563d310a5, max-turns 120, artifacts verdict.json — 2026-12-26T19:03:18Z

## Goal (implementer restatement)

- RR-ansi-text-08: Cut the named-color list to what is used. It is also inaccurate.
- Delete the CSS color names and their 15 methods.
- Keep the background methods.
- Replace the three uses in Nuru samples (timewarp-nuru recommendation T30). Callers who want a palette color can pass a code to WithStyle.
- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Review

- Round 1: Done

## Notes

Task 065 assigns the Terminal deletion to T14 and the three sample replacements to T30 in timewarp-nuru. Before editing, the Terminal sources had the CSS block, all 15 methods and both background regions.

The two source files matched snapshot eb0ee81da. No Terminal caller used a removed name. To preserve the Nuru sample colors, use `WithStyle("\x1b[38;5;209m")` for Coral, `WithStyle("\x1b[38;5;220m")` for Gold and `WithStyle("\x1b[38;5;17m")` for Navy.

## Results

Removed the 139 CSS foreground constants and 15 string extensions because the palette approximations were inaccurate. This breaks callers using those names. All 16 background methods, ANSI foreground colors, text formatting and custom codes through `WithStyle` remain available.

### How to validate

- Smoke — Run the build and the individual test files below. Compare the public declarations in the two changed files with the base branch.
- Expect — All tests pass. Only the 139 CSS constants and 15 CSS methods disappear. The background methods and ConsoleColor mappings remain unchanged.
- `./bin/dev build` passed with zero warnings and errors.
- `dotnet run --file tests/ansi-string-utils-01-basic.cs` passed (21).
- `dotnet run --file tests/ansi-string-utils-02-wrap-text.cs` passed (17).
- `dotnet run --file tests/hyperlink-01-basic.cs` passed (25).
- `dotnet run --file tests/layout-06-emoji-ansi.cs` passed (1).
- `dotnet run --file tests/layout-09-terminal-extensions.cs` passed (4).
- `dotnet run --file tests/panel-widget-01-basic.cs` passed (23).
- `dotnet run --file tests/panel-widget-02-terminal-extensions.cs` passed (9).
- `dotnet run --file tests/panel-widget-03-word-wrap.cs` passed (10).
- `dotnet run --file tests/rule-widget-01-basic.cs` passed (11).
- `dotnet run --file tests/rule-widget-02-terminal-extensions.cs` passed (9).
- `dotnet run --file tests/table-widget-02-borders.cs` passed (6).
- `dotnet run --file tests/table-widget-03-styling.cs` passed (11).
- `dotnet run --file tests/table-widget-05-shrink.cs` passed (16).
- `dotnet run --file tests/terminal-static-05-widgets.cs` passed (16).
- `dotnet run --file tests/terminal-static-06-color.cs` passed (14).
- `ganda repo audit --fix` passed (47 passed, 0 failed, one advisory for two unmatched paths in existing documentation).

### Review disposition

- Round 1, effort 2, roster general. Disposition: accepted-exceptions, 0 open.
- Counts: bug 0, suggestion 1 (wontfix), nit 0.
- M1 (suggestion, wontfix): Nuru uses more removed names than the three this card lists. No Terminal change is needed. The remaining work belongs to TimeWarpEngineering/timewarp-nuru#671, which waits for the next Terminal release. The full list is under Learnings.
- Review files: `review/review-framework.md`, `review/round-1/merged.md`.

## Learnings

- Misread in the restatement: it calls the sample work "timewarp-nuru recommendation T30". T30 is a recommendation of the Terminal review in task 065, filed as timewarp-nuru#671. The Nuru review has its own, unrelated T30 (timewarp-nuru#683).
- The card's "three uses in Nuru samples" is an undercount. A search of the Nuru master checkout on 2026-12-27 found these, for timewarp-nuru#671:
  - `samples/fluent/06-testing/fluent-testing-colored-output.cs:116-118` calls `Coral()`, `Gold()` and `Navy()`.
  - `samples/fluent/06-testing/fluent-testing-terminal-injection.cs:142-144` uses `AnsiColors.Coral`, `AnsiColors.DeepPink` and `AnsiColors.DodgerBlue`.
  - `documentation/user/features/terminal-abstractions.md:164-171` and `:194-195` show the removed methods and constants.
- Codes for the two names missing from Notes: DeepPink is `\x1b[38;5;198m` and DodgerBlue is `\x1b[38;5;33m`.
