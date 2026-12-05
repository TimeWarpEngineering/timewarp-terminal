#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Demonstrates the Rule widget for horizontal divider lines with centered titles.
#endregion

#region Design
// GitHub issue: https://github.com/TimeWarpEngineering/timewarp-terminal/issues/89
#endregion

using TimeWarp.Terminal;

TimeWarpTerminal timeWarpTerminal = TimeWarpTerminal.Default;

timeWarpTerminal
  .WriteLine()
  .WriteLine("Rule Widget Demo".Cyan().Bold())
  .WriteLine("Demonstrates horizontal divider lines with optional centered text")
  .WriteLine();

timeWarpTerminal
  .WriteLine("1. Simple Rule (no title):")
  .WriteRule()
  .WriteLine();

timeWarpTerminal
  .WriteLine("2. Rule with centered title:")
  .WriteRule("Section Title")
  .WriteLine();

timeWarpTerminal
  .WriteLine("3. Rule with styled title:")
  .WriteRule("Results".Cyan().Bold())
  .WriteLine();

timeWarpTerminal
  .WriteLine("4. Different line styles:")
  .WriteLine()
  .WriteLine("   Thin (default):")
  .WriteRule("Thin Style", LineStyle.Thin)
  .WriteLine()
  .WriteLine("   Doubled:")
  .WriteRule("Doubled Style", LineStyle.Doubled)
  .WriteLine()
  .WriteLine("   Heavy:")
  .WriteRule("Heavy Style", LineStyle.Heavy)
  .WriteLine();

timeWarpTerminal
  .WriteLine("5. Colored rules (using styled text):")
  .WriteRule("Success".Green())
  .WriteRule("Warning".Yellow())
  .WriteRule("Error".Red())
  .WriteLine();

timeWarpTerminal
  .WriteLine("6. Practical example - fluent chaining:")
  .WriteLine()
  .WriteRule("Build Output")
  .WriteLine("  Compiling project...")
  .WriteLine("  Build succeeded.")
  .WriteLine()
  .WriteRule("Test Results", LineStyle.Doubled)
  .WriteLine("  ✓ 42 tests passed")
  .WriteLine("  ✗ 0 tests failed")
  .WriteLine();

return 0;
