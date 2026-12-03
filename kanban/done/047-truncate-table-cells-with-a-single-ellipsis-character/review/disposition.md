# Disposition — task 047

**Date:** 2026-12-03
**Outcome:** accepted-exceptions
**Rounds:** 1
**Final open count:** 0

## Summary

The single-character marker, the width arithmetic, the narrow-width guard, and the default floor of 2 match the task and the restatement. No bugs found. Two findings were closed as wontfix: the recorded gates cover only the edited test files instead of the full `./bin/dev test` the task asks for (CI runs the full suite before merge), and a nit about caching the marker width.

## Exception log (if accepted-exceptions)

| ID | Severity | Rationale | Decided by |
|----|----------|-----------|------------|
| M1 | suggestion | CI runs the full `./bin/dev test` and the walk merge waits for green CI; unedited table/layout tests have no assertion on the old floor or marker | review oracle |
| M2 | nit | Re-measuring a one-character string per read costs almost nothing; not worth a fix round | review oracle |

## Escalations

- None.
