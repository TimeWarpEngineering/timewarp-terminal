#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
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
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.ForegroundColor = ConsoleColor.Red;

      // Assert
      testTerminal.ForegroundColor.ShouldBe(ConsoleColor.Red);

      await Task.CompletedTask;
    }

    public static async Task Should_get_and_set_background_color()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.BackgroundColor = ConsoleColor.Blue;

      // Assert
      testTerminal.BackgroundColor.ShouldBe(ConsoleColor.Blue);

      await Task.CompletedTask;
    }

    public static async Task Should_default_foreground_color_to_unknown()
    {
      // Arrange & Act
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.ForegroundColor.ShouldBe((ConsoleColor)(-1));

      await Task.CompletedTask;
    }

    public static async Task Should_default_background_color_to_unknown()
    {
      // Arrange & Act
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.BackgroundColor.ShouldBe((ConsoleColor)(-1));

      await Task.CompletedTask;
    }

    public static async Task Should_reset_foreground_to_unknown()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.ForegroundColor = ConsoleColor.Green;

      // Act
      testTerminal.ResetColor();

      // Assert
      testTerminal.ForegroundColor.ShouldBe((ConsoleColor)(-1));

      await Task.CompletedTask;
    }

    public static async Task Should_reset_background_to_unknown()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.BackgroundColor = ConsoleColor.Yellow;

      // Act
      testTerminal.ResetColor();

      // Assert
      testTerminal.BackgroundColor.ShouldBe((ConsoleColor)(-1));

      await Task.CompletedTask;
    }

    public static async Task Should_reset_both_colors()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.ForegroundColor = ConsoleColor.Cyan;
      testTerminal.BackgroundColor = ConsoleColor.Magenta;

      // Act
      testTerminal.ResetColor();

      // Assert
      testTerminal.ForegroundColor.ShouldBe((ConsoleColor)(-1));
      testTerminal.BackgroundColor.ShouldBe((ConsoleColor)(-1));

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.TerminalColorState
#endregion
