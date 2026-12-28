#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Terminal color-state and control-utility facade tests.
#endregion
#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TerminalStaticColor
{
  [TestTag("Terminal")]
  public class TerminalStaticColorStateTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalStaticColorStateTests>();

    public static async Task Should_get_foreground_color()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { ForegroundColor = ConsoleColor.Cyan };
      Terminal.Instance = testTerminal;

      try
      {
        ConsoleColor consoleColor = Terminal.ForegroundColor;

        consoleColor.ShouldBe(ConsoleColor.Cyan);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_set_foreground_color()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.ForegroundColor = ConsoleColor.Magenta;

        testTerminal.ForegroundColor.ShouldBe(ConsoleColor.Magenta);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_background_color()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { BackgroundColor = ConsoleColor.DarkBlue };
      Terminal.Instance = testTerminal;

      try
      {
        ConsoleColor consoleColor = Terminal.BackgroundColor;

        consoleColor.ShouldBe(ConsoleColor.DarkBlue);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_set_background_color()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.BackgroundColor = ConsoleColor.DarkGreen;

        testTerminal.BackgroundColor.ShouldBe(ConsoleColor.DarkGreen);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_reset_color()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;
      testTerminal.ForegroundColor = ConsoleColor.Red;
      testTerminal.BackgroundColor = ConsoleColor.Blue;

      try
      {
        Terminal.ResetColor();

        testTerminal.ForegroundColor.ShouldBe((ConsoleColor)(-1));
        testTerminal.BackgroundColor.ShouldBe((ConsoleColor)(-1));
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_beep()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.Beep();

        testTerminal.BeepCount.ShouldBe(1);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_beep_with_frequency_and_duration()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.Beep(800, 200);

        testTerminal.BeepCount.ShouldBe(1);
        testTerminal.LastBeepFrequency.ShouldBe(800);
        testTerminal.LastBeepDuration.ShouldBe(200);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_treat_control_c_as_input()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { TreatControlCAsInput = true };
      Terminal.Instance = testTerminal;

      try
      {
        bool treatAsInput = Terminal.TreatControlCAsInput;

        treatAsInput.ShouldBeTrue();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_set_treat_control_c_as_input()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.TreatControlCAsInput = true;

        testTerminal.TreatControlCAsInput.ShouldBeTrue();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_title()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { Title = "Test Title" };
      Terminal.Instance = testTerminal;

      try
      {
        string title = Terminal.Title;

        title.ShouldBe("Test Title");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_set_title()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.Title = "New Title";

        testTerminal.Title.ShouldBe("New Title");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_key_available()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;
      testTerminal.QueueKey(ConsoleKey.A);

      try
      {
        bool available = Terminal.KeyAvailable;

        available.ShouldBeTrue();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_key_available_false_when_empty()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        bool available = Terminal.KeyAvailable;

        available.ShouldBeFalse();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

  }
}
