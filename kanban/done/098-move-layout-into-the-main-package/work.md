## Goal (implementer restatement)

- Move Layout into the main package
`TimeWarp.Terminal.Layout` was split off to keep Flexbox out of the main package. The main package has since taken Flexbox. Both share a version, are released together, and the main package opens its internals to Layout. Move the source files into the main package and end the separate one.
- Search our repositories again for `TimeWarp.Terminal.Layout`.
- Move the source files and the tests. Keep the namespace unless a type name collides.
- Merge the second facade class into the first, and delete `InternalsVisibleTo` between the two.
- Remove the project from the solution, the pack list, the release checks and the documents.
- Say in the Design region why Layout is part of the main package.
- Build, and run the tests and the samples.
- Change no behavior here. Other tasks correct the sizes and delete dead code.
- Marking the old package as deprecated on nuget.org is a step for Steven after a release. Write it in the results.

## Session

- Implementing task 098 in the claimed worktree on 2026-12-27.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T20:36:14Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 5cbbf4f7-8808-4c59-9f66-dac353eda57c, max-turns 120, artifacts verdict.json — 2026-12-26T20:38:29Z

## Review

- Round 1: Done

## Notes

- The local TimeWarpEngineering master checkouts and GitHub organization code search for `TimeWarp.Terminal.Layout` showed documentation and catalog entries in timewarp-software, demo material in timewarp-jenzi and a task note in timewarp-ganda. No external application package reference was found.
- Pack and release checks discover packable projects under source. Removing the project drops it from both sets. The test runfiles already share the tests directory and now reference the main project.
- The dev test command has no files parameter. Each affected runfile ran separately.

## Results

TimeWarp.Terminal now includes Flexbox layouts alongside the widgets that already use Flexbox. The namespace and rendering logic stay the same. Consumers should remove the separate Layout package reference and replace `TerminalLayout.WriteLayout` with `Terminal.WriteLayout`. The solution, CI checks, coverage filter, documentation and dashboard sample now use the single package.

After the release, Steven should mark `TimeWarp.Terminal.Layout` deprecated on nuget.org and point users to `TimeWarp.Terminal`.

### Review disposition

- Round 1, effort 2, roster `general`, reviewed commit `006817fbef30529e4df454fde8a3fab5169b4653`.
- Outcome: accepted-exceptions. Bugs 0, suggestions 0, nits 2. Open 0, fixed 0, wontfix 2.
- M1 (nit, wontfix): `releasing.md` no longer says that a project that must not ship sets `IsPackable=false`. The next bullet still says the packable set comes from `IsPackable`, and one project remains under `source/`.
- M2 (nit, wontfix): the record covers the 13 test files the change edits, not the full suite. The change moves code without altering rendering, a search found no type name collisions, and the CI workflow runs the full suite on the pull request.
- Files: `review/review-framework.md` and `review/round-1/`.

### How to validate

- Smoke — Build, run the affected tests and run the dashboard with only the main project referenced.
- Expect — One TimeWarp.Terminal package and its symbols. The dashboard renders two panels above a table. The existing width, wrapping and color checks pass.
- `./bin/dev build` passed with zero warnings and errors after removing an extra blank line flagged by IDE2000. Verified the sole nupkg contains TimeWarp.Terminal.dll with LayoutBuilder and WriteLayout.
- `dotnet run --file tests/continuous-integration-build-01-gate.cs` passed.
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
- `dotnet run --file tests/rendering-01-width-range.cs` passed.
- `dotnet run --file tests/table-widget-11-word-wrap.cs` passed.
- `dotnet run --file samples/emoji-table-widget.cs` passed.
- `dotnet run --file samples/hyperlink-widget.cs` passed.
- `dotnet run --file samples/layout-dashboard.cs` passed.
- `dotnet run --file samples/panel-widget.cs` passed.
- `dotnet run --file samples/rule-widget.cs` passed.
- `dotnet run --file samples/table-widget.cs` passed.
- `ganda repo audit --fix` passed with 47 checks, zero failures and one existing advisory for the unmatched `[_Imports.cs]` pattern in .editorconfig line 11.
