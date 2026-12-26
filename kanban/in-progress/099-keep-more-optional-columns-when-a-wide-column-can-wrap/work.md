## Session

- Implementation: Codex (2026-12-27)
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T22:52:58Z

## Goal (implementer restatement)

Keep more optional columns when a wide column can wrap
Optional columns drop until the rest fit at their full, unwrapped width. One long value in a column that could wrap can therefore hide other columns, for example in `ganda usage`. When a growing column that wraps states a `MinWidth`, count it with that width.
- Use the stated `MinWidth` of a wrapping, growing column when deciding which optional columns drop.
- Leave tables without a `MinWidth` exactly as they are, and test that.
- Add a test in which a long value wraps and the optional column stays.
- Update the comment and the readme sentence that state the rule.
- `ganda usage` gets the benefit only when it states a `MinWidth`. Write that in the results.

## Results

A long value can now wrap without hiding optional columns when a growing text column declares a `MinWidth`. The drop check uses that column's effective floor. Other columns still count at natural width, and redirected output keeps its natural sizing. `ganda usage` gets the benefit only when it states a `MinWidth` on a wrapping text column.

### How to validate

- Smoke — Render a bordered table with a 60-cell title, a 10-cell title minimum and a 10-cell optional value at widths 27 and 26.
- Expect — At 27 cells the title wraps across six lines and the optional value stays visible. At 26 it drops. With wrapping disabled or the minimum removed, it drops at 27 too.
- `./bin/dev build` passed with zero warnings and errors after correcting a TWA0023 variable name.
- `dotnet run --file tests/table-widget-10-column-roles.cs` passed all 11 tests.
- `ganda repo audit --fix` passed 47 checks with zero failures. One advisory remains for the existing unmatched `[_Imports.cs]` pattern at `.editorconfig:11`.
