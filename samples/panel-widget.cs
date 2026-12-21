#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Demonstrates the Panel widget for bordered boxes with headers and styled content.
#endregion

#region Design
// GitHub issue: https://github.com/TimeWarpEngineering/timewarp-terminal/issues/90
#endregion

using TimeWarp.Terminal;

TimeWarpTerminal timeWarpTerminal = TimeWarpTerminal.Default;

timeWarpTerminal
  .WriteLine()
  .WriteLine("Panel Widget Demo".Cyan().Bold())
  .WriteLine("Demonstrates bordered boxes with optional headers and styled content")
  .WriteLine();

timeWarpTerminal
  .WriteLine("1. Simple Panel:")
  .WritePanel("This is important information")
  .WriteLine();

timeWarpTerminal
  .WriteLine("2. Panel with header:")
  .WritePanel("Content goes here", "Notice")
  .WriteLine();

timeWarpTerminal
  .WriteLine("3. Different border styles:")
  .WriteLine()
  .WriteLine("   Rounded (default):")
  .WritePanel(panelBuilder => panelBuilder
    .Header("Rounded")
    .Content("Soft corners ╭╮╰╯")
    .Border(BorderStyle.Rounded))
  .WriteLine()
  .WriteLine("   Square:")
  .WritePanel(panelBuilder => panelBuilder
    .Header("Square")
    .Content("Sharp corners ┌┐└┘")
    .Border(BorderStyle.Square))
  .WriteLine()
  .WriteLine("   Double:")
  .WritePanel(panelBuilder => panelBuilder
    .Header("Double")
    .Content("Double lines ╔╗╚╝")
    .Border(BorderStyle.Doubled))
  .WriteLine()
  .WriteLine("   Heavy:")
  .WritePanel(panelBuilder => panelBuilder
    .Header("Heavy")
    .Content("Thick lines ┏┓┗┛")
    .Border(BorderStyle.Heavy))
  .WriteLine();

timeWarpTerminal
  .WriteLine("4. Multi-line content:")
  .WritePanel(panelBuilder => panelBuilder
    .Header("Team Members")
    .Content("Alice - Developer\nBob - Designer\nCharlie - Manager")
    .Border(BorderStyle.Rounded))
  .WriteLine();

timeWarpTerminal
  .WriteLine("5. Padding options:")
  .WriteLine()
  .WriteLine("   Default padding (horizontal=1, vertical=0):")
  .WritePanel("Compact")
  .WriteLine()
  .WriteLine("   More padding (horizontal=3, vertical=1):")
  .WritePanel(panelBuilder => panelBuilder
    .Content("Spacious content")
    .Padding(3, 1))
  .WriteLine();

timeWarpTerminal
  .WriteLine("6. Colored borders:")
  .WritePanel(panelBuilder => panelBuilder
    .Header("Success".Green())
    .Content("Operation completed successfully")
    .BorderColor(AnsiColors.Green))
  .WritePanel(panelBuilder => panelBuilder
    .Header("Warning".Yellow())
    .Content("Proceed with caution")
    .BorderColor(AnsiColors.Yellow))
  .WritePanel(panelBuilder => panelBuilder
    .Header("Error".Red())
    .Content("Something went wrong")
    .BorderColor(AnsiColors.Red))
  .WriteLine();

timeWarpTerminal
  .WriteLine("7. Fixed width panel (30 characters):")
  .WritePanel(panelBuilder => panelBuilder
    .Header("Fixed")
    .Content("30 chars wide")
    .Width(30))
  .WriteLine();

timeWarpTerminal
  .WriteLine("8. Styled header and content:")
  .WritePanel(panelBuilder => panelBuilder
    .Header("💠 Ardalis".Cyan().Bold())
    .Content("Steve 'Ardalis' Smith\n" + "Software Architect".Gray())
    .Border(BorderStyle.Rounded)
    .BorderColor(AnsiColors.Cyan)
    .Padding(2, 1))
  .WriteLine();

timeWarpTerminal
  .WriteLine("9. Pre-configured Panel via builder:")
  .WritePanel(panelBuilder => panelBuilder
    .Header("Configuration")
    .Content("Environment: Production\nDebug: false\nVersion: 1.0.0")
    .Border(BorderStyle.Doubled)
    .BorderColor(AnsiColors.Magenta)
    .PaddingHorizontal(2)
    .PaddingVertical(1))
  .WriteLine();

timeWarpTerminal
  .WriteLine("10. Practical example - fluent chaining:")
  .WriteLine()
  .WriteRule("Build Summary")
  .WritePanel(panelBuilder => panelBuilder
    .Header("Build Status".Bold())
    .Content($"{"Project:".Gray()}  TimeWarp.Terminal\n" +
             $"{"Status:".Gray()}   {"✓ Success".Green()}\n" +
             $"{"Duration:".Gray()} 2.34s")
    .Border(BorderStyle.Rounded)
    .BorderColor(AnsiColors.BrightGreen)
    .Padding(2, 1))
  .WriteLine();

return 0;
