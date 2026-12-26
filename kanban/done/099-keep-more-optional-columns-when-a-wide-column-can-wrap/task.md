# Keep more optional columns when a wide column can wrap

## Description

Optional columns drop until the rest fit at their full, unwrapped width. One long value in a column that could wrap can therefore hide other columns, for example in `ganda usage`. When a growing column that wraps states a `MinWidth`, count it with that width.

## Depends on

- 068
- 081

## Evidence

RR-widgets-10 in `repo-review/disposition.md` of task 065. The current rule comes from task 049 and is tested by `tests/table-widget-10-column-roles.cs`.

## Checklist

- [x] Use the stated `MinWidth` of a wrapping, growing column when deciding which optional columns drop.
- [x] Leave tables without a `MinWidth` exactly as they are, and test that.
- [x] Add a test in which a long value wraps and the optional column stays.
- [x] Update the comment and the readme sentence that state the rule.

## Constraints

- `ganda usage` gets the benefit only when it states a `MinWidth`. Write that in the results.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Decision 4 of the repository review in task 065. Steven asked on 2026-12-26 to take the suggestions of the reviews. The options and reasons are in `rfc/rfc.md` there.
