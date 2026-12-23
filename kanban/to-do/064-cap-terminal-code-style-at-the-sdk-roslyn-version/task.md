# Cap Terminal CodeStyle at the SDK Roslyn version

## Description

Task 063 reproduced CS9057 after upgrading Microsoft.CodeAnalysis.CSharp.CodeStyle from 5.12.0 to 5.13.0. The pinned SDK 11.0.101 hosts Roslyn 5.12. CodeStyle executes inside the SDK compiler host. The NetAnalyzers version is independent of the Roslyn API version. Follow the SourceGenerators 061 sdk-roslyn ceiling precedent.

## Checklist

- [ ] Configure `Microsoft.CodeAnalysis.CSharp.CodeStyle=sdk-roslyn` in the repository NuGet update ceiling configuration. Keep the requested scope focused.
- [ ] Run a fresh scoped NuGet outdated dry run and document the held version.
- [ ] Run the Terminal build and tests using the pinned SDK. Check that Microsoft.CodeAnalysis.NetAnalyzers remains independently eligible.
- [ ] Run the repository audit and retain its baseline fixes. Record commands and results in work.md.

## Session

- Created: 01a298f1-c3b6-74d3-bd0e-a36f0d16333c (2026-12-23)

## Notes

This task removes the recurring update blocker for task 063. Keep package version decisions to the normal audit policy. No release or refresh execution in this task.
