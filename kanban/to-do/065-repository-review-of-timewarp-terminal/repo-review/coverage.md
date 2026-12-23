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
| 7 `ansi-text` source files (listed in scope.md) | ansi-text | examined | read in full |
| 6 `ansi-text` test files (listed in scope.md) | ansi-text | examined | read with braces, attributes, comments, and blank lines filtered out |
| Width of characters in real terminals | ansi-text | unverified | compared with Unicode 16 data only |
| Test and build results for ansi-text | ansi-text | unverified | no repository test or build was run; two scratch checks outside the repository, one on 2.0.0-beta.10 |
| 13 `layout` source files (listed in scope.md) | layout | examined | read in full |
| 10 `layout` test files (listed in scope.md) | layout | examined | read in full |
| Cause of the over-wide lines in 70 random layouts | layout | unverified | seen in a scratch run, not traced (RR-layout-02) |
| Test and build results for layout | layout | unverified | no repository test or build was run; two scratch checks outside the repository on 2.0.0-beta.10 |
| 33 `delivery` files (listed in scope.md) | delivery | examined | read in full; `.gitignore` without its comments |
| Release pipeline against real NuGet and GitHub | delivery | unverified | read only; RR-delivery-01 was not reproduced |
| `dev build` in a subfolder, and `bin/dev` against the snapshot source | delivery | unverified | the first by reading only; the second not compared |
| Test, build, and audit results for delivery | delivery | unverified | none was run; one CI log was read, and `bin/dev verify-samples` was run once in a subfolder |
| Readme, `documentation/`, skill, glossary, license, and `samples/` (15 files) | docs-samples | examined | read in full |
| `assets/` (3 files) | docs-samples | examined | type, size, and use only |
| `.agent/workspace/` (3 files) | docs-samples | examined | one read in full, two only in their first 60 lines |
| `.memsearch/memory/` (2 files) | docs-samples | examined | the first read in full, the second in its first 80 lines plus keyword searches |
| Samples in a real terminal | docs-samples | unverified | no sample was run; one table was rendered at 80 columns in a scratch project on 2.0.0-beta.10 |
| Dependents outside this machine | docs-samples | unverified | only repositories checked out here were searched, plus crunchit on GitHub |
| Terminal API used by the pinned Jaribu, Amuru, Amuru.Tools, and Nuru packages | x (synthesis) | examined | every compiled type and member reference listed; DevCli ships as source and was searched as text |
| Effect of the proposed API deletions on this repository's tests and dev CLI | x (synthesis) | unverified | derived from those references; nothing was built or run |
