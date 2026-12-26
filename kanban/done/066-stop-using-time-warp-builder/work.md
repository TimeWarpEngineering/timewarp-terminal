## Goal (implementer restatement)

`TimeWarp.Builder` holds two small interfaces, `IBuilder<T>` and `INestedBuilder<T>`. The builders here implement them, and nothing takes a builder as one of these interfaces. The package is being retired, so remove the interfaces from the builders and drop the dependency.
- Search again for code that uses `IBuilder<>` or `INestedBuilder<>` as a type: a parameter, a field, a constraint, a cast or a pattern. If there is one, stop and write it in `work.md` before going on.
- Remove the interfaces from the builder declarations. Keep every `Build()` and `Done()` method and what it returns.
- Remove the package reference, its version, the global `using` and every sentence that names the package.
- Build and run the tests and the samples.
- Add no replacement interface of our own.
- Do not cut a release here.

## Session

- Implementation by Codex under ganda task work 066 (2026-12-27).
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T17:54:26Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 150dc8c3-7c70-4df4-a8d5-d3b5f31f17b2, max-turns 80, artifacts verdict.json — 2026-12-26T17:56:19Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2026-12-26T18:06:24Z

## Review

- Round 1: Blocked — open M1, M2
- Round 2: Done
## Notes

- Searched all C# files for both interface names before editing. Only the four class declarations matched. No parameter, field, constraint, cast, pattern or other consumer used either interface.
- The source diff removes only interface clauses, global imports and dependency metadata. All method bodies and return types are unchanged. Existing kanban history is preserved.
- The dev CLI lists no files parameter for test. Ran every test file sequentially. The CancelKeyPress file lacks the Jaribu guard but has a standalone top-level program. Its output confirmed all checks passed.

## Results

Removed the retiring TimeWarp.Builder dependency from Terminal and Layout. LayoutBuilder, PanelBuilder, RuleBuilder and TableBuilder keep their fluent methods and return types. Consumers that assign these builders to IBuilder<T> must use the concrete types. Updated dependency documentation to reflect the remaining Flexbox reference.

### How to validate

- Smoke — Build both packages, inspect their NuGet manifests and run the test and sample commands below in sequence.
- Expect — Neither package pulls in TimeWarp.Builder. The tests pass and the samples print their widgets, dashboard and hyperlink demonstration.
- `./bin/dev build` restored Layout and passed with zero warnings and errors. Both projects resolved Build.Tasks 2.0.1-beta.5. Neither restored assets file nor either package manifest contains TimeWarp.Builder.
- All 54 test files passed on the final package versions (581 Jaribu tests across 53 files plus the standalone CancelKeyPress checks). The Layout test assets confirm Jaribu 1.0.0-beta.27. All six samples printed output.
- `dotnet run --file tests/ansi-string-utils-01-basic.cs` passed.
- `dotnet run --file tests/ansi-string-utils-02-wrap-text.cs` passed.
- `dotnet run --file tests/ansi-string-utils-03-emoji-width.cs` passed.
- `dotnet run --file tests/ansi-string-utils-04-split-lines.cs` passed.
- `dotnet run --file tests/cancel-key-press-01-basic.cs` passed.
- `dotnet run --file tests/console-encoding-01-basic.cs` passed.
- `dotnet run --file tests/continuous-integration-build-01-gate.cs` passed.
- `dotnet run --file tests/hyperlink-01-basic.cs` passed.
- `dotnet run --file tests/layout-01-basic.cs` passed.
- `dotnet run --file tests/layout-02-row-column.cs` passed.
- `dotnet run --file tests/layout-03-grow.cs` passed.
- `dotnet run --file tests/layout-04-wrap.cs` passed.
- `dotnet run --file tests/layout-05-nesting.cs` passed.
- `dotnet run --file tests/layout-06-emoji-ansi.cs` passed.
- `dotnet run --file tests/layout-07-rounding.cs` passed.
- `dotnet run --file tests/layout-08-min-width.cs` passed.
- `dotnet run --file tests/layout-09-terminal-extensions.cs` passed.
- `dotnet run --file tests/layout-10-widgets.cs` passed.
- `dotnet run --file tests/panel-widget-01-basic.cs` passed.
- `dotnet run --file tests/panel-widget-02-terminal-extensions.cs` passed.
- `dotnet run --file tests/panel-widget-03-word-wrap.cs` passed.
- `dotnet run --file tests/plain-main-01-capture.cs` passed.
- `dotnet run --file tests/rich-input-01-basic.cs` passed.
- `dotnet run --file tests/rule-widget-01-basic.cs` passed.
- `dotnet run --file tests/rule-widget-02-terminal-extensions.cs` passed.
- `dotnet run --file tests/stream-access-01-basic.cs` passed.
- `dotnet run --file tests/stream-access-02-terminal.cs` passed.
- `dotnet run --file tests/table-widget-01-basic.cs` passed.
- `dotnet run --file tests/table-widget-02-borders.cs` passed.
- `dotnet run --file tests/table-widget-03-styling.cs` passed.
- `dotnet run --file tests/table-widget-04-expand.cs` passed.
- `dotnet run --file tests/table-widget-05-shrink.cs` passed.
- `dotnet run --file tests/table-widget-06-emoji.cs` passed.
- `dotnet run --file tests/table-widget-07-grow.cs` passed.
- `dotnet run --file tests/table-widget-08-shrink-drop.cs` passed.
- `dotnet run --file tests/table-widget-09-natural-width.cs` passed.
- `dotnet run --file tests/table-widget-10-column-roles.cs` passed.
- `dotnet run --file tests/table-widget-11-word-wrap.cs` passed.
- `dotnet run --file tests/table-widget-12-max-lines.cs` passed.
- `dotnet run --file tests/terminal-color-state-01-basic.cs` passed.
- `dotnet run --file tests/terminal-control-utilities-01-basic.cs` passed.
- `dotnet run --file tests/terminal-cursor-properties.cs` passed.
- `dotnet run --file tests/terminal-static-01-basic.cs` passed.
- `dotnet run --file tests/terminal-static-02-properties.cs` passed.
- `dotnet run --file tests/terminal-static-03-operations.cs` passed.
- `dotnet run --file tests/terminal-static-04-format.cs` passed.
- `dotnet run --file tests/terminal-static-05-widgets.cs` passed.
- `dotnet run --file tests/terminal-static-06-color.cs` passed.
- `dotnet run --file tests/terminal-static-08-color.cs` passed.
- `dotnet run --file tests/terminal-static-08-geometry.cs` passed.
- `dotnet run --file tests/terminal-static-08-streams.cs` passed.
- `dotnet run --file tests/terminal-window-buffer-geometry.cs` passed.
- `dotnet run --file tests/test-terminal-context-01-integration.cs` passed.
- `dotnet run --file tests/unicode-width-01-basic.cs` passed.
- `dotnet run --file samples/emoji-table-widget.cs` passed.
- `dotnet run --file samples/hyperlink-widget.cs` passed.
- `dotnet run --file samples/layout-dashboard.cs` passed.
- `dotnet run --file samples/panel-widget.cs` passed.
- `dotnet run --file samples/rule-widget.cs` passed.
- `dotnet run --file samples/table-widget.cs` passed.
- `ganda repo audit --fix` passed with 47 checks, zero failures and one advisory for two unmatched paths. Package versions stayed unchanged.

### Review

- Round 1, effort 1, roster `general`, reviewed at `c86fb9b`: 2 open (1 suggestion, 1 nit), 0 fixed, 0 wontfix. No bug found in the source change.
- M1 (suggestion, fixed in round 2): the recorded test run predated the package pins this branch ships, and covered 28 of 54 test files.
- M2 (nit, fixed in round 2): `documentation/dependents.md` lost the timewarp-builder row while that repo still references `TimeWarp.Terminal`.
- The fix pass validated all test files and samples on the final pins (M1) and restored timewarp-builder after timewarp-jaribu in Known Dependents (M2). Builder task 031 owns its eventual removal.
- Round 2, effort 1, roster `general`, reviewed at `a62ae53`: 0 open, 2 fixed (1 suggestion, 1 nit), 0 wontfix. No new finding.
- Disposition: clean after 2 rounds. Records: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`.
- The restatement matches the task; no misread. The reviewer ran no build, test or audit.
