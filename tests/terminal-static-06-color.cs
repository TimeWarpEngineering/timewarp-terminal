#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test Terminal static class color overloads
#endregion
#region Design
// CA1849: We deliberately test sync methods in async test methods
#endregion
#pragma warning disable CA1849

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TerminalStaticColor
{
  [TestTag("Terminal")]
  public class TerminalStaticColorTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalStaticColorTests>();

    public static async Task Should_write_with_foreground_color()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.Write("Red text", ConsoleColor.Red);

        testTerminal.Output.ShouldContain(AnsiColors.BrightRed);
        testTerminal.Output.ShouldContain("Red text");
        testTerminal.Output.ShouldContain(AnsiColors.Reset);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_writeline_with_foreground_color()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WriteLine("Green text", ConsoleColor.Green);

        testTerminal.Output.ShouldContain(AnsiColors.BrightGreen);
        testTerminal.Output.ShouldContain("Green text");
        testTerminal.Output.ShouldContain(AnsiColors.Reset);
        testTerminal.Output.ShouldEndWith(Environment.NewLine);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_writeline_with_foreground_and_background_color()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WriteLine("Colored text", ConsoleColor.White, ConsoleColor.Blue);

        testTerminal.Output.ShouldContain(AnsiColors.BrightWhite);
        testTerminal.Output.ShouldContain(AnsiColors.BgBrightBlue);
        testTerminal.Output.ShouldContain("Colored text");
        testTerminal.Output.ShouldContain(AnsiColors.Reset);
        testTerminal.Output.ShouldEndWith(Environment.NewLine);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_error_line_with_foreground_color()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WriteErrorLine("Error message", ConsoleColor.Red);

        testTerminal.ErrorOutput.ShouldContain(AnsiColors.BrightRed);
        testTerminal.ErrorOutput.ShouldContain("Error message");
        testTerminal.ErrorOutput.ShouldContain(AnsiColors.Reset);
        testTerminal.ErrorOutput.ShouldEndWith(Environment.NewLine);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_writetable_with_colors()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WriteTable(
          tableBuilder => tableBuilder
            .AddColumn("Name")
            .AddColumn("Value")
            .AddRow("Foo", "123"),
          ConsoleColor.White,
          ConsoleColor.DarkBlue);

        testTerminal.Output.ShouldContain(AnsiColors.BrightWhite);
        testTerminal.Output.ShouldContain(AnsiColors.BgBlue);
        testTerminal.Output.ShouldContain("Foo");
        testTerminal.Output.ShouldContain("123");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_writepanel_with_colors()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WritePanel(
          panelBuilder => panelBuilder
            .Header("Test Panel")
            .Content("Panel content"),
          ConsoleColor.White,
          ConsoleColor.DarkBlue);

        testTerminal.Output.ShouldContain(AnsiColors.BrightWhite);
        testTerminal.Output.ShouldContain(AnsiColors.BgBlue);
        testTerminal.Output.ShouldContain("Test Panel");
        testTerminal.Output.ShouldContain("Panel content");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_handle_null_message_with_color()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.Write(null, ConsoleColor.Red);
        Terminal.Write(null, ConsoleColor.Red, ConsoleColor.Blue);
        Terminal.WriteLine(null, ConsoleColor.Red);
        Terminal.WriteLine(null, ConsoleColor.Red, ConsoleColor.Blue);
        Terminal.WriteErrorLine(null, ConsoleColor.Red);
        Terminal.WriteErrorLine(null, ConsoleColor.Red, ConsoleColor.Blue);

        testTerminal.AllOutput.ShouldNotContain("\u001b");
        testTerminal.Output.ShouldBe(Environment.NewLine + Environment.NewLine);
        testTerminal.ErrorOutput.ShouldBe(Environment.NewLine + Environment.NewLine);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_map_all_console_colors_correctly()
    {
      Dictionary<ConsoleColor, (string Foreground, string Background)> expected = new()
      {
        [ConsoleColor.Black] = ("\x1b[30m", "\x1b[40m"),
        [ConsoleColor.DarkRed] = ("\x1b[31m", "\x1b[41m"),
        [ConsoleColor.DarkGreen] = ("\x1b[32m", "\x1b[42m"),
        [ConsoleColor.DarkYellow] = ("\x1b[33m", "\x1b[43m"),
        [ConsoleColor.DarkBlue] = ("\x1b[34m", "\x1b[44m"),
        [ConsoleColor.DarkMagenta] = ("\x1b[35m", "\x1b[45m"),
        [ConsoleColor.DarkCyan] = ("\x1b[36m", "\x1b[46m"),
        [ConsoleColor.Gray] = ("\x1b[37m", "\x1b[47m"),
        [ConsoleColor.DarkGray] = ("\x1b[90m", "\x1b[100m"),
        [ConsoleColor.Red] = ("\x1b[91m", "\x1b[101m"),
        [ConsoleColor.Green] = ("\x1b[92m", "\x1b[102m"),
        [ConsoleColor.Yellow] = ("\x1b[93m", "\x1b[103m"),
        [ConsoleColor.Blue] = ("\x1b[94m", "\x1b[104m"),
        [ConsoleColor.Magenta] = ("\x1b[95m", "\x1b[105m"),
        [ConsoleColor.Cyan] = ("\x1b[96m", "\x1b[106m"),
        [ConsoleColor.White] = ("\x1b[97m", "\x1b[107m")
      };

      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        foreach (ConsoleColor consoleColor in Enum.GetValues<ConsoleColor>())
        {
          AnsiColors.GetForeground(consoleColor).ShouldBe(expected[consoleColor].Foreground);
          AnsiColors.GetBackground(consoleColor).ShouldBe(expected[consoleColor].Background);

          testTerminal.ClearOutput();
          Terminal.Write($"Test {consoleColor}", consoleColor);

          testTerminal.Output.ShouldStartWith(expected[consoleColor].Foreground);
          testTerminal.Output.ShouldContain(AnsiColors.Reset);
          testTerminal.Output.ShouldContain($"Test {consoleColor}");
        }
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_map_dark_and_normal_colors_to_distinct_sgr_codes()
    {
      (ConsoleColor Dark, ConsoleColor Normal)[] pairs =
      [
        (ConsoleColor.DarkRed, ConsoleColor.Red),
        (ConsoleColor.DarkGreen, ConsoleColor.Green),
        (ConsoleColor.DarkYellow, ConsoleColor.Yellow),
        (ConsoleColor.DarkBlue, ConsoleColor.Blue),
        (ConsoleColor.DarkMagenta, ConsoleColor.Magenta),
        (ConsoleColor.DarkCyan, ConsoleColor.Cyan),
        (ConsoleColor.DarkGray, ConsoleColor.Gray),
        (ConsoleColor.Black, ConsoleColor.White)
      ];

      foreach ((ConsoleColor darkConsoleColor, ConsoleColor normalConsoleColor) in pairs)
      {
        AnsiColors.GetForeground(darkConsoleColor).ShouldNotBe(AnsiColors.GetForeground(normalConsoleColor));
        AnsiColors.GetBackground(darkConsoleColor).ShouldNotBe(AnsiColors.GetBackground(normalConsoleColor));
      }

      AnsiColors.GetForeground(ConsoleColor.DarkGray).ShouldBe("\x1b[90m");
      AnsiColors.GetForeground(ConsoleColor.Gray).ShouldBe("\x1b[37m");

      await Task.CompletedTask;
    }

    public static async Task Should_write_with_foreground_and_background_color()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.Write("Highlighted", ConsoleColor.Black, ConsoleColor.Yellow);
        Terminal.WriteErrorLine("Fatal", ConsoleColor.White, ConsoleColor.DarkRed);

        testTerminal.Output.ShouldContain(AnsiColors.Black);
        testTerminal.Output.ShouldContain(AnsiColors.BgBrightYellow);
        testTerminal.Output.ShouldContain("Highlighted");
        testTerminal.Output.ShouldContain(AnsiColors.Reset);
        testTerminal.Output.ShouldNotEndWith(Environment.NewLine);

        testTerminal.ErrorOutput.ShouldContain(AnsiColors.BrightWhite);
        testTerminal.ErrorOutput.ShouldContain(AnsiColors.BgRed);
        testTerminal.ErrorOutput.ShouldContain("Fatal");
        testTerminal.ErrorOutput.ShouldContain(AnsiColors.Reset);
        testTerminal.ErrorOutput.ShouldEndWith(Environment.NewLine);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_reapply_table_color_after_embedded_border_reset()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WriteTable(
          tableBuilder => tableBuilder
            .AddColumn("Name")
            .AddRow("Foo")
            .BorderColor(AnsiColors.Yellow),
          ConsoleColor.Cyan);

        testTerminal.Output.ShouldContain(AnsiColors.Yellow);
        testTerminal.Output.ShouldContain(AnsiColors.Reset + AnsiColors.BrightCyan);
        testTerminal.Output.ShouldContain("Foo");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_plain_text_when_color_not_supported()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { SupportsColor = false };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.Write("no color", ConsoleColor.Red);
        Terminal.WriteLine("still none", ConsoleColor.Green, ConsoleColor.Black);
        Terminal.WriteErrorLine("error plain", ConsoleColor.Yellow);

        testTerminal.AllOutput.ShouldNotContain("\u001b");
        testTerminal.Output.ShouldContain("no color");
        testTerminal.Output.ShouldContain("still none");
        testTerminal.ErrorOutput.ShouldContain("error plain");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_error_line_plain_when_error_redirected()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new()
      {
        SupportsColor = true,
        IsErrorRedirected = true
      };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WriteErrorLine("Error message", ConsoleColor.Red);
        Terminal.WriteErrorLine("Fatal", ConsoleColor.White, ConsoleColor.DarkRed);
        Terminal.WriteLine("stdout still colored", ConsoleColor.Green);

        testTerminal.ErrorOutput.ShouldNotContain("\u001b");
        testTerminal.ErrorOutput.ShouldContain("Error message");
        testTerminal.ErrorOutput.ShouldContain("Fatal");
        testTerminal.Output.ShouldContain(AnsiColors.BrightGreen);
        testTerminal.Output.ShouldContain("stdout still colored");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_widgets_plain_when_color_not_supported()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40, SupportsColor = false };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WritePanel("panel content", header: null, foregroundColor: ConsoleColor.White, backgroundColor: ConsoleColor.DarkBlue);
        Terminal.WriteTable(tableBuilder => tableBuilder.AddColumn("H").AddRow("V"), ConsoleColor.Cyan);
        testTerminal.WriteTable(tableBuilder => tableBuilder.AddColumn("X").AddRow("Y"), ConsoleColor.Red);

        testTerminal.Output.ShouldNotContain("\u001b");
        testTerminal.Output.ShouldContain("panel content");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }
  }
}
