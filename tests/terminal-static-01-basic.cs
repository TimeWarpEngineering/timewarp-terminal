#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test Terminal static facade class
#endregion
#region Design
// CA1849: We deliberately test sync methods in async test methods
#endregion
#pragma warning disable CA1849

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TerminalStatic
{
  [TestTag("Terminal")]
  public class TerminalStaticBasicTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalStaticBasicTests>();

    public static async Task Should_default_instance_to_timewarp_terminal()
    {
      ITerminal terminal = Terminal.Instance;

      terminal.ShouldNotBeNull();
      terminal.ShouldBeOfType<TimeWarpTerminal>();

      await Task.CompletedTask;
    }

    public static async Task Should_allow_setting_custom_instance()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();

      try
      {
        Terminal.Instance = testTerminal;

        Terminal.Instance.ShouldBe(testTerminal);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_throw_when_setting_null_instance()
    {
      ITerminal terminal = Terminal.Instance;

      try
      {
        Should.Throw<ArgumentNullException>(() => Terminal.Instance = null!);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_to_instance()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.Write("Hello");

        testTerminal.Output.ShouldBe("Hello");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_empty_string_for_null()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.Write(null);

        testTerminal.Output.ShouldBe(string.Empty);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_writeline_to_instance()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WriteLine("Hello");

        testTerminal.Output.ShouldBe("Hello" + Environment.NewLine);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_writeline_with_no_args()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WriteLine();

        testTerminal.Output.ShouldBe(Environment.NewLine);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_writeline_async()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        await Terminal.WriteLineAsync("Async");

        testTerminal.Output.ShouldBe("Async" + Environment.NewLine);
      }
      finally
      {
        Terminal.Instance = terminal;
      }
    }

    public static async Task Should_write_error_line()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WriteErrorLine("Error");

        testTerminal.ErrorOutput.ShouldBe("Error" + Environment.NewLine);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_error_line_async()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        await Terminal.WriteErrorLineAsync("AsyncError");

        testTerminal.ErrorOutput.ShouldBe("AsyncError" + Environment.NewLine);
      }
      finally
      {
        Terminal.Instance = terminal;
      }
    }
  }
}
