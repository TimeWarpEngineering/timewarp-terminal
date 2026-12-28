#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test color state properties on ITerminal
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TerminalColorState
{
  [TestTag("Terminal")]
  public class TerminalColorStateTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalColorStateTests>();

    public static async Task Should_get_and_set_foreground_color()
    {
      using TestTerminal testTerminal = new();

      testTerminal.ForegroundColor = ConsoleColor.Red;

      testTerminal.ForegroundColor.ShouldBe(ConsoleColor.Red);

      await Task.CompletedTask;
    }

    public static async Task Should_get_and_set_background_color()
    {
      using TestTerminal testTerminal = new();

      testTerminal.BackgroundColor = ConsoleColor.Blue;

      testTerminal.BackgroundColor.ShouldBe(ConsoleColor.Blue);

      await Task.CompletedTask;
    }

    public static async Task Should_default_foreground_color_to_unknown()
    {
      using TestTerminal testTerminal = new();

      testTerminal.ForegroundColor.ShouldBe((ConsoleColor)(-1));

      await Task.CompletedTask;
    }

    public static async Task Should_default_background_color_to_unknown()
    {
      using TestTerminal testTerminal = new();

      testTerminal.BackgroundColor.ShouldBe((ConsoleColor)(-1));

      await Task.CompletedTask;
    }

    public static async Task Should_reset_foreground_to_unknown()
    {
      using TestTerminal testTerminal = new();
      testTerminal.ForegroundColor = ConsoleColor.Green;

      testTerminal.ResetColor();

      testTerminal.ForegroundColor.ShouldBe((ConsoleColor)(-1));

      await Task.CompletedTask;
    }

    public static async Task Should_reset_background_to_unknown()
    {
      using TestTerminal testTerminal = new();
      testTerminal.BackgroundColor = ConsoleColor.Yellow;

      testTerminal.ResetColor();

      testTerminal.BackgroundColor.ShouldBe((ConsoleColor)(-1));

      await Task.CompletedTask;
    }

    public static async Task Should_reset_both_colors()
    {
      using TestTerminal testTerminal = new();
      testTerminal.ForegroundColor = ConsoleColor.Cyan;
      testTerminal.BackgroundColor = ConsoleColor.Magenta;

      testTerminal.ResetColor();

      testTerminal.ForegroundColor.ShouldBe((ConsoleColor)(-1));
      testTerminal.BackgroundColor.ShouldBe((ConsoleColor)(-1));

      await Task.CompletedTask;
    }
  }
}
