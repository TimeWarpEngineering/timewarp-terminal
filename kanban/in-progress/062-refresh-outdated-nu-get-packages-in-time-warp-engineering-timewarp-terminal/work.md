# Work: task 062

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-terminal (filter TimeWarp*).
- TimeWarp.Builder 2.1.0-beta.2 -> 2.1.0-beta.3.
- TimeWarp.Flexbox 2.0.0-beta.4 -> 2.0.0-beta.5.
- TimeWarp.Build.Tasks 2.0.1-beta.3 -> 2.0.1-beta.4 (dev-only pin, bumped in this same task).
- TimeWarp.SourceGenerators 1.0.0-beta.22 -> 1.0.0-beta.23 (dev-only pin, bumped in this same task).
- After the bump, build; commit the bump; for each new diagnostic id run `ganda repo fix <ID> --dry-run`, apply shipped code fixes with `ganda repo fix <ID>`, hand-fix the rest (never TWA0053 via the fixer).
- Edit Directory.Packages.props in this repo only.
- Set <Version> in source/Directory.Build.props from 2.0.0-beta.9 to 2.0.0-beta.10.
