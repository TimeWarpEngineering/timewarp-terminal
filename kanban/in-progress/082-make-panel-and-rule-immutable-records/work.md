## Session

- Implementation: 01a2b476-7eca-7990-bdc4-75d2e6d81641 (2026-12-27), Codex, uncapped.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-26T22:28:57Z

## Goal (implementer restatement)

- RR-widgets-12: Make widget models immutable and delete the hand-written copies.
- Make `Panel` and `Rule` immutable records with `init` properties.
- A builder step becomes `Panel = Panel with { … }`, and `Build()` returns the current value, so the copies go.
- `Table` can follow with an immutable `TableColumn` and rows copied in `AddRow`.
- The snapshot tests assert that two builds are different objects, which still holds when a setter ran between them.
- Check that each place still looks as described before changing it.
- Change only what this card names. Stop before a release.

## Notes

Confirmed both builders copy every property in Build(). TableBuilder still copies lists and shares mutable columns. The card describes Table as a follow-up, so this change covers Panel and Rule.

## Results

Panel and Rule are immutable records. Each builder setter creates a new snapshot with `with`, so Build() can return the current instance without copying each property. Callers that previously assigned properties after building must use a builder or a `with` expression. Records also provide value equality.

### How to validate

- Smoke — Build each widget twice, change the builder, then build again.
- Expect — The first two calls return the same instance. The third produces a different instance and the first retains its original values.
- `./bin/dev build` passed with zero warnings and zero errors.
- `dotnet run --file tests/panel-widget-01-basic.cs` passed all 23 tests.
- `dotnet run --file tests/rule-widget-01-basic.cs` passed all 11 tests.
- `ganda repo audit --fix` passed 47 checks with zero failures. One pre-existing advisory flags the unmatched `[_Imports.cs]` pattern at `.editorconfig` line 11.
