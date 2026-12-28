#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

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
      using TestTerminal testTerminal = new();

      testTerminal.CursorLeft = 5;

      testTerminal.CursorLeft.ShouldBe(5);

      await Task.CompletedTask;
    }

    public static async Task Should_get_and_set_cursor_top()
    {
      using TestTerminal testTerminal = new();

      testTerminal.CursorTop = 10;

      testTerminal.CursorTop.ShouldBe(10);

      await Task.CompletedTask;
    }

    public static async Task Should_get_and_set_cursor_visible()
    {
      using TestTerminal testTerminal = new();

      testTerminal.CursorVisible = false;

      testTerminal.CursorVisible.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_default_cursor_visible_to_true()
    {
      using TestTerminal testTerminal = new();

      testTerminal.CursorVisible.ShouldBeTrue();

      await Task.CompletedTask;
    }

    public static async Task Should_set_cursor_position_still_works()
    {
      using TestTerminal testTerminal = new();

      testTerminal.SetCursorPosition(15, 25);

      testTerminal.CursorLeft.ShouldBe(15);
      testTerminal.CursorTop.ShouldBe(25);

      await Task.CompletedTask;
    }

    public static async Task Should_get_cursor_position_still_works()
    {
      using TestTerminal testTerminal = new();
      testTerminal.SetCursorPosition(20, 30);

      (int left, int top) = testTerminal.GetCursorPosition();

      left.ShouldBe(20);
      top.ShouldBe(30);

      await Task.CompletedTask;
    }

    public static async Task Should_cursor_properties_sync_with_position_methods()
    {
      using TestTerminal testTerminal = new();

      testTerminal.CursorLeft = 12;
      testTerminal.CursorTop = 8;
      (int left, int top) = testTerminal.GetCursorPosition();

      left.ShouldBe(12);
      top.ShouldBe(8);

      testTerminal.SetCursorPosition(5, 3);

      testTerminal.CursorLeft.ShouldBe(5);
      testTerminal.CursorTop.ShouldBe(3);

      await Task.CompletedTask;
    }

    public static async Task Should_get_cursor_position_atomically_from_real_terminal()
    {
      TimeWarpTerminal timeWarpTerminal = TimeWarpTerminal.Default;

      (int left, int top) = Should.NotThrow(timeWarpTerminal.GetCursorPosition);

      left.ShouldBeGreaterThanOrEqualTo(0);
      top.ShouldBeGreaterThanOrEqualTo(0);

      await Task.CompletedTask;
    }
  }
}
