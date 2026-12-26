# Decisions

Steven asked on 2026-12-26, before the night: follow the finished reviews in tier order, file the tasks, take the suggestions and launch them. The answers below are the suggested ones. He did not go through them one by one.

## Answers to the owner questions

1. Flexbox stays in the main package.
2. Layout moves into the main package, and the separate package ends.
3. The builders drop `IBuilder<T>` and the dependency on TimeWarp.Builder, which is being retired.
4. A wrapping column that states a `MinWidth` counts with that width when optional columns are dropped.
5. The format overloads and `FormatProvider` are deleted.
6. The static `Terminal.CancelKeyPress` is deleted.
7. Widget colors follow `SupportsColor`.

## Recommendations

| Recommendation | Decision | Date |
|---|---|---|
| T1 | Filed as task 067 | 2026-12-26 |
| T2 | Filed as task 068 | 2026-12-26 |
| T3 | Filed as task 069 | 2026-12-26 |
| T4 | Filed as task 070 | 2026-12-26 |
| T5 | Filed as task 071 | 2026-12-26 |
| T6 | Filed as task 072 | 2026-12-26 |
| T7 | Filed as task 073 | 2026-12-26 |
| T8 | Filed as TimeWarpEngineering/timewarp-nuru#652 | 2026-12-26 |
| T9 | Filed as task 074 | 2026-12-26 |
| T10 | Filed as task 075 | 2026-12-26 |
| T11 | Filed as task 076 | 2026-12-26 |
| T12 | Filed as task 077 | 2026-12-26 |
| T13 | Filed as task 078 | 2026-12-26 |
| T14 | Filed as task 079 | 2026-12-26 |
| T15 | Filed as task 080 | 2026-12-26 |
| T16 | Filed as task 081 | 2026-12-26 |
| T17 | Filed as task 082 | 2026-12-26 |
| T18 | Filed as task 083 | 2026-12-26 |
| T19 | Filed as task 084 | 2026-12-26 |
| T20 | Filed as task 085 | 2026-12-26 |
| T21 | Filed as task 086 | 2026-12-26 |
| T22 | Filed as task 087 | 2026-12-26 |
| T23 | Filed as task 088 | 2026-12-26 |
| T24 | Filed as task 089 | 2026-12-26 |
| T25 | Filed as TimeWarpEngineering/timewarp-source-generators#074 | 2026-12-26 |
| T26 | Filed as task 090 | 2026-12-26 |
| T27 | Filed as task 091 | 2026-12-26 |
| T28 | Filed as task 092 | 2026-12-26 |
| T29 | Filed as TimeWarpEngineering/timewarp-ganda#949 | 2026-12-26 |
| T30 | Filed as TimeWarpEngineering/timewarp-nuru#671 | 2026-12-26 |
| T31 | Filed as task 093 | 2026-12-26 |
| T32 | Filed as task 094 | 2026-12-26 |
| T33 | Filed as task 095 | 2026-12-26 |
| T34 | Filed as task 096 | 2026-12-26 |
| T35 | Filed as task 097 | 2026-12-26 |
| T36 | Turned down. Layout moves into the main package and the builders drop `IBuilder<T>`, so there is no dependency to declare. | 2026-12-26 |

Four more tasks come from the seven decisions: moving Layout, the drop order of columns, the format overloads, and colors in redirected output. The dependency on TimeWarp.Builder goes in task 066.
