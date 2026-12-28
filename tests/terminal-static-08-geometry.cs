#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Terminal cursor and window-geometry facade tests.
#endregion
#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TerminalStaticGeometry
{
  [TestTag("Terminal")]
  public class TerminalStaticGeometryTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalStaticGeometryTests>();

    public static async Task Should_get_cursor_left()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { CursorLeft = 10 };
      Terminal.Instance = testTerminal;

      try
      {
        int left = Terminal.CursorLeft;

        left.ShouldBe(10);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_set_cursor_left()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.CursorLeft = 20;

        testTerminal.CursorLeft.ShouldBe(20);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_cursor_top()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { CursorTop = 5 };
      Terminal.Instance = testTerminal;

      try
      {
        int top = Terminal.CursorTop;

        top.ShouldBe(5);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_set_cursor_top()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.CursorTop = 15;

        testTerminal.CursorTop.ShouldBe(15);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_cursor_visible()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { CursorVisible = false };
      Terminal.Instance = testTerminal;

      try
      {
        bool visible = Terminal.CursorVisible;

        visible.ShouldBeFalse();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_set_cursor_visible()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.CursorVisible = false;

        testTerminal.CursorVisible.ShouldBeFalse();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_window_height()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowHeight = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        int height = Terminal.WindowHeight;

        height.ShouldBe(40);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_window_height_after_test_terminal_change()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        testTerminal.WindowHeight = 50;

        Terminal.WindowHeight.ShouldBe(50);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_window_width()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 150 };
      Terminal.Instance = testTerminal;

      try
      {
        int width = Terminal.WindowWidth;

        width.ShouldBe(150);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_buffer_width()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { BufferWidth = 200 };
      Terminal.Instance = testTerminal;

      try
      {
        int width = Terminal.BufferWidth;

        width.ShouldBe(200);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_buffer_width_after_test_terminal_change()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        testTerminal.BufferWidth = 250;

        Terminal.BufferWidth.ShouldBe(250);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_buffer_height()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { BufferHeight = 500 };
      Terminal.Instance = testTerminal;

      try
      {
        int height = Terminal.BufferHeight;

        height.ShouldBe(500);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_buffer_height_after_test_terminal_change()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        testTerminal.BufferHeight = 600;

        Terminal.BufferHeight.ShouldBe(600);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

  }
}
