# Stop using TimeWarp.Builder

## Description

`TimeWarp.Builder` holds two small interfaces, `IBuilder<T>` and `INestedBuilder<T>`. The builders here implement them, and nothing takes a builder as one of these interfaces. The package is being retired, so remove the interfaces from the builders and drop the dependency.

## Evidence

Read on 2026-12-26 in `master`:

- `Directory.Packages.props:16`, `source/timewarp-terminal/timewarp-terminal.csproj:22` and the global usings of both projects
- `IBuilder<T>`: `layout-builder.cs:12` in the Layout project, `widgets/panel-widget.cs:259`, `widgets/rule-widget.cs:112` and `widgets/table-builder.cs:29`
- `readme.md:7` and `:15`, `documentation/dependents.md` and `skills/terminal/SKILL.md:10`, which name the dependency

## Checklist

- [x] Search again for code that uses `IBuilder<>` or `INestedBuilder<>` as a type: a parameter, a field, a constraint, a cast or a pattern. If there is one, stop and write it in `work.md` before going on.
- [x] Remove the interfaces from the builder declarations. Keep every `Build()` and `Done()` method and what it returns.
- [x] Remove the package reference, its version, the global `using` and every sentence that names the package.
- [x] Build and run the tests and the samples.

## Constraints

- Add no replacement interface of our own.
- Do not cut a release here.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Decision on RR-core-03 of the repository review in TimeWarpEngineering/timewarp-builder#030: retire the package. TimeWarpEngineering/timewarp-builder#031 finishes the retirement.
