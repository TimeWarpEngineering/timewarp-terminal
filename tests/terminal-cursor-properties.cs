#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test cursor properties on ITerminal
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TerminalCursorProperties
{

  [TestTag("Terminal")]
  public class TerminalCursorPropertyTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalCursorPropertyTests>();

    public static async Task Should_get_and_set_cursor_left()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.CursorLeft = 5;

      // Assert
      testTerminal.CursorLeft.ShouldBe(5);

      await Task.CompletedTask;
    }

    public static async Task Should_get_and_set_cursor_top()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.CursorTop = 10;

      // Assert
      testTerminal.CursorTop.ShouldBe(10);

      await Task.CompletedTask;
    }

    public static async Task Should_get_and_set_cursor_visible()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.CursorVisible = false;

      // Assert
      testTerminal.CursorVisible.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_default_cursor_visible_to_true()
    {
      // Arrange & Act
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.CursorVisible.ShouldBeTrue();

      await Task.CompletedTask;
    }

    public static async Task Should_set_cursor_position_still_works()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.SetCursorPosition(15, 25);

      // Assert
      testTerminal.CursorLeft.ShouldBe(15);
      testTerminal.CursorTop.ShouldBe(25);

      await Task.CompletedTask;
    }

    public static async Task Should_get_cursor_position_still_works()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.SetCursorPosition(20, 30);

      // Act
      (int left, int top) = testTerminal.GetCursorPosition();

      // Assert
      left.ShouldBe(20);
      top.ShouldBe(30);

      await Task.CompletedTask;
    }

    public static async Task Should_cursor_properties_sync_with_position_methods()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act - Set via property, get via method
      testTerminal.CursorLeft = 12;
      testTerminal.CursorTop = 8;
      (int left, int top) = testTerminal.GetCursorPosition();

      // Assert
      left.ShouldBe(12);
      top.ShouldBe(8);

      // Act - Set via method, get via property
      testTerminal.SetCursorPosition(5, 3);

      // Assert
      testTerminal.CursorLeft.ShouldBe(5);
      testTerminal.CursorTop.ShouldBe(3);

      await Task.CompletedTask;
    }

    public static async Task Should_get_cursor_position_atomically_from_real_terminal()
    {
      // Arrange - TimeWarpTerminal uses the atomic Console.GetCursorPosition()
      TimeWarpTerminal timeWarpTerminal = TimeWarpTerminal.Default;

      // Act - must not throw, even when the console is redirected (falls back to (0, 0))
      (int left, int top) = Should.NotThrow(timeWarpTerminal.GetCursorPosition);

      // Assert
      left.ShouldBeGreaterThanOrEqualTo(0);
      top.ShouldBeGreaterThanOrEqualTo(0);

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.TerminalCursorProperties
#endregion
