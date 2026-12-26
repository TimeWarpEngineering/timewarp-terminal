# Move Layout into the main package

## Description

`TimeWarp.Terminal.Layout` was split off to keep Flexbox out of the main package. The main package has since taken Flexbox. Both share a version, are released together, and the main package opens its internals to Layout. Move the source files into the main package and end the separate one.

## Depends on

- 066

## Evidence

RR-layout-08 in `repo-review/disposition.md` of task 065. The only use found outside this repository is a copy of the layout sample in timewarp-jenzi.

## Checklist

- [x] Search our repositories again for `TimeWarp.Terminal.Layout`.
- [x] Move the source files and the tests. Keep the namespace unless a type name collides.
- [x] Merge the second facade class into the first, and delete `InternalsVisibleTo` between the two.
- [x] Remove the project from the solution, the pack list, the release checks and the documents.
- [x] Say in the Design region why Layout is part of the main package.
- [x] Build, and run the tests and the samples.

## Constraints

- Change no behavior here. Other tasks correct the sizes and delete dead code.
- Marking the old package as deprecated on nuget.org is a step for Steven after a release. Write it in the results.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Decision 2 of the repository review in task 065. Steven asked on 2026-12-26 to take the suggestions of the reviews. The options and reasons are in `rfc/rfc.md` there.
