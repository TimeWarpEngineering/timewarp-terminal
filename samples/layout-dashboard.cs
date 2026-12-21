#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal-layout/timewarp-terminal-layout.csproj

#region Purpose
// Demonstrates flexbox-composed terminal layouts with rows and grow tables.
#endregion

using TimeWarp.Flexbox;
using TimeWarp.Terminal;

TimeWarpTerminal timeWarpTerminal = TimeWarpTerminal.Default;

timeWarpTerminal
  .WriteLine()
  .WriteLine("Layout Dashboard Demo".Cyan().Bold())
  .WriteLine("Column of a status-bar row and a grow table")
  .WriteLine();

timeWarpTerminal.WriteLayout(layoutBuilder => layoutBuilder
  .Direction(FlexDirection.Column)
  .Gap(1)
  .Row(rowLayoutBuilder => rowLayoutBuilder
    .Gap(2)
    .Item(flexItemBuilder => flexItemBuilder.Grow(1), panelBuilder => panelBuilder
      .Header("Status".Green())
      .Content("Build: OK\nTests: 12 passed")
      .BorderColor(AnsiColors.Green))
    .Item(flexItemBuilder => flexItemBuilder.Grow(1), panelBuilder => panelBuilder
      .Header("Version".Cyan())
      .Content("TimeWarp.Terminal.Layout\n2.0.0-beta.1")
      .BorderColor(AnsiColors.Cyan)))
  .Row(rowLayoutBuilder => rowLayoutBuilder
    .Item(flexItemBuilder => flexItemBuilder.Grow(1), tableBuilder => tableBuilder
      .AddColumns("Suite", "Result", "Duration")
      .AddRow("unit", "pass".Green(), "0.4s")
      .AddRow("integration", "pass".Green(), "1.2s")
      .AddRow("samples", "pass".Green(), "0.8s"))));

timeWarpTerminal.WriteLine();

return 0;
