#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal-layout/timewarp-terminal-layout.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test ITerminal WriteLayout + static TerminalLayout facade
#endregion
// CA1849: We deliberately test sync methods in async test methods
#pragma warning disable CA1849

using TimeWarp.Flexbox;

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.FlexLayout.TerminalExtensions
{

  [TestTag("Layout")]
  public class LayoutTerminalExtensionTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<LayoutTerminalExtensionTests>();

    public static async Task Should_write_layout_honoring_window_width()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 50 };

      testTerminal.WriteLayout(layoutBuilder => layoutBuilder
        .Direction(FlexDirection.Row)
        .Gap(2)
        .Item(flexItemBuilder => flexItemBuilder.Grow(1), "Left")
        .Item(flexItemBuilder => flexItemBuilder.Grow(1), "Right"));

      testTerminal.Output.ShouldContain("Left");
      testTerminal.Output.ShouldContain("Right");

      string[] outputLines = testTerminal.Output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
      foreach (string line in outputLines)
      {
        AnsiStringUtils.GetVisibleLength(line).ShouldBeLessThanOrEqualTo(50);
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_via_static_facade_using_instance_swap()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        TerminalLayout.WriteLayout(layoutBuilder => layoutBuilder
          .Direction(FlexDirection.Column)
          .Item("Alpha")
          .Item("Beta"));

        testTerminal.Output.ShouldContain("Alpha");
        testTerminal.Output.ShouldContain("Beta");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_layout_with_color_when_supported()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40, SupportsColor = true };

      testTerminal.WriteLayout(
        layoutBuilder => layoutBuilder
          .Direction(FlexDirection.Column)
          .Item("Colored layout"),
        ConsoleColor.Cyan);

      testTerminal.Output.ShouldContain(AnsiColors.BrightCyan);
      testTerminal.Output.ShouldContain("\u001b");
      testTerminal.Output.ShouldContain("Colored layout");

      await Task.CompletedTask;
    }

    public static async Task Should_write_layout_plain_when_color_not_supported()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40, SupportsColor = false };

      testTerminal.WriteLayout(
        layoutBuilder => layoutBuilder
          .Direction(FlexDirection.Column)
          .Item("Plain layout"),
        ConsoleColor.Red,
        ConsoleColor.DarkBlue);

      testTerminal.Output.ShouldContain("Plain layout");
      testTerminal.Output.ShouldNotContain("\u001b");

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.FlexLayout.TerminalExtensions
#endregion
