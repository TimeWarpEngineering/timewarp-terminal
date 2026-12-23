# Coverage

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| 16 `core-io` source files (listed in scope.md) | core-io | examined | read in full |
| 19 `core-io` test files (listed in scope.md) | core-io | examined | 3 read in full; 16 read with comments and setup lines filtered out |
| Windows behaviour of `TimeWarpTerminal` | core-io | unverified | only the Linux `System.Console.dll` was decompiled |
| Test and build results | core-io | unverified | nothing was run |
| 18 `widgets` source files (listed in scope.md) | widgets | examined | code read in full; XML comments filtered out in the extension files and the facade |
| 18 `widgets` test files (listed in scope.md) | widgets | examined | read with braces, attributes, and blank lines filtered out; comments also filtered in `table-widget-01` to `-06` |
| Test and build results for widgets | widgets | unverified | no test or build was run; one probe outside the repository reproduced RR-widgets-01 on 2.0.0-beta.10 |
