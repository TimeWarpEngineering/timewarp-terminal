## Session

- Implementation: 01a2b3b5-7d5f-79c3-9b1c-95ca75711dac (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T19:01:04Z

## Goal (implementer restatement)

- RR-ansi-text-08: Cut the named-color list to what is used. It is also inaccurate.
- Delete the CSS color names and their 15 methods.
- Keep the background methods.
- Replace the three uses in Nuru samples (timewarp-nuru recommendation T30). Callers who want a palette color can pass a code to WithStyle.
- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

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
