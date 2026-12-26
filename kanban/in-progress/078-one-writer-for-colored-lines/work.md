## Goal (implementer restatement)

- One writer for colored lines.
- RR-widgets-07: One colored-line writer instead of four, and one route per widget.
- Widget colors follow `SupportsColor`.
- Widgets share one internal line writer built on `WithStyle`.
- Facade widget methods call their extension method.
- Keep the color arguments and the short `WriteTable` and `WritePanel` overloads.
- Layout uses the public `WithStyle`.
- RR-core-io-11: The six plain-text color overloads share one helper.
- RR-ansi-text-10: Links use one internal `Format(ITerminal, url, displayText)`, and `AnsiHyperlinks` becomes internal.
- Check that each place still looks as described before changing it.
- Change only what this card names. Stop before a release.

## Session

2026-12-27, task 078. Checked the post-071 tree. Layout now shares the core assembly. The explicit overload retention instruction in What to do supersedes the earlier review suggestion to delete them.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T22:11:06Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session f9b782d0-3b82-47be-99da-5ec3e97ebf91, max-turns 120, artifacts verdict.json — 2026-12-26T22:12:50Z

## Review

- Round 1: Done

## Notes

- The original RR-core-io-11 finding in task 065 identifies the six overloads in terminal-static.write.cs. They retain their signatures and null handling.
- CA1062 required checking the terminal at the two public hyperlink entry points. Each then calls the shared formatter for its write.
- Removed the obsolete public CreateLink example from the terminal skill. Existing callers can use `"text".Link(url)` for an OSC 8 string or `terminal.WriteLink(url)` for a capability-aware write with the URL as the label.

## Results

Tables, panels and layouts share a line writer that honors SupportsColor and restores the widget style after embedded resets. The static facade delegates widget writes to the extensions, and six plain-text overloads share one color formatter that preserves the redirected stderr fallback. Link writes now share one capability check. AnsiHyperlinks is internal, so the tests use the public string and terminal extensions.

### Review disposition

- Rounds: 1. Effort 2, roster `general`. Reviewed commit 1b92040bc70996f9ec082d31505ab841828e4268.
- Final counts: bug 0, suggestion 0, nit 0. No finding is open, fixed, or wontfix.
- Disposition: `clean`. The goal restatement matches the task.
- Artifacts: `review/review-framework.md` and `review/round-1/` (written by the host).

### How to validate

- Smoke by running the commands below in order. The dev test command has no files parameter, so the test runfiles run sequentially.
- Expect plain output when color or links are disabled, no added color on redirected stderr, natural table width on redirected output, and sanitized URL fallback text with the requested newline behavior.
- `./bin/dev build` passed with zero warnings and errors after moving the terminal null checks to satisfy CA1062.
- `dotnet run --file tests/hyperlink-01-basic.cs` passed all 25 tests.
- `dotnet run --file tests/terminal-static-06-color.cs` passed all 14 tests.
- `dotnet run --file tests/terminal-static-05-widgets.cs` passed all 16 tests.
- `dotnet run --file tests/layout-09-terminal-extensions.cs` passed all 4 tests.
- `dotnet run --file tests/panel-widget-02-terminal-extensions.cs` passed all 10 tests.
- `dotnet run --file tests/rule-widget-02-terminal-extensions.cs` passed all 9 tests.
- `dotnet run --file tests/table-widget-09-natural-width.cs` passed all 6 tests.
- `ganda repo audit --fix` passed 47 checks with zero failures. One existing advisory concerns the unmatched `[_Imports.cs]` pattern in .editorconfig line 11, outside this card.
