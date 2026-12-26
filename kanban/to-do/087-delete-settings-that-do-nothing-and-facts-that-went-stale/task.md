# Delete settings that do nothing and facts that went stale

## Description

The repository review found the problems below. This task fixes them together.

## Checklist

- [ ] **RR-delivery-10:** Delete configuration that does nothing.
- [ ] **RR-delivery-11:** Stale facts in Design regions, comments, and telemetry.md (includes documentation drift).

## What to do

Delete settings that do nothing and facts that went stale. in `.editorconfig`, `dev.jsonc`, the props files, and the dev CLI. Turn `IDE1006` on and look at the result before deleting the naming rules. Whatever `ganda repo audit --fix` writes back stays.

## Findings

### RR-delivery-10

- **Where:** | Setting | Why it does nothing |
  |---------|---------------------|
  | About 110 lines of naming rules, `.editorconfig:215-329` | `IDE1006`, the rule that reports them, is off at `:427`. timewarp-nuru has it as `warning` |
  | `globalusingsanalyzer0001` to `0003`, `.editorconfig:416-418` | that analyzer package is not referenced; `TW0007` at `:431` replaced it |
  | `TWA002`, `.editorconfig:421` | the org rules have four digits, such as `TWA0038` |
  | A comment naming `Scripts/Documentation/...`, `.editorconfig:342` | the folder does not exist |
  | `checkVersionStrategy`, `.tools/timewarp/dev-cli/dev.jsonc:3-5` | removed from DevCli, which ignores it |
  | `InterceptorsNamespaces`, `Directory.Build.props:38-42` | only the dev CLI uses Nuru, and its own props file sets it again |
  | Two conditions for one property, `source/Directory.Build.props:22-23` | GitHub sets both variables, so one `Or` condition is enough |
- **Fix:** delete them. For the naming rules, first turn `IDE1006` on and see what it reports; keep them
  if the result is acceptable, since the rules match the org's naming style. `ganda repo audit --fix`
  owns part of `.editorconfig`, so check that it does not put the lines back.

### RR-delivery-11

- **Where:** - `endpoints/test.cs:10` says 47 test files. There are 54.
  - `Directory.Packages.props:8-13,18-19` explains the versions beta.15 and beta.26 of Amuru and Nuru, and
    beta.12 and beta.15 of Jaribu. The file pins beta.17, beta.28, and beta.25.
  - `tools/dev-cli/Directory.Build.props:16` says `ITerminal` has no async methods. `IConsole`, which it
    extends, has `WriteLineAsync`. The same file says DevCli uses reflection for JSON (`:23`), but the
    pinned version uses generated code. IL2026 and IL3050 may no longer need to be switched off; a build
    would show it.
  - `CA5399`, `IL2104`, and `IL3053` are switched off there with no reason given.
  - `tools/dev-cli/telemetry.md:5` lists four DevCli commands (documentation drift). The package now also
    adds `audit`, `doctor`, and benchmark commands.
- **Fix:** remove numbers that change from the text, and keep only the reason that still holds.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot eb0ee81da.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file the recommendations of the finished repository reviews, with the suggested answers, and to start them. This card is recommendation T22 of the repository review in task 065. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.
