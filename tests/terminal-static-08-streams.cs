#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Terminal stream, encoding, redirection, and rich-input facade tests.
#endregion
using System.Text;

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TerminalStaticStreams
{
  [TestTag("Terminal")]
  public class TerminalStaticStreamTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalStaticStreamTests>();

    public static async Task Should_open_standard_input()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Stream stream = Terminal.OpenStandardInput();

        stream.ShouldBe(testTerminal.StandardInputStream);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_open_standard_output()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Stream stream = Terminal.OpenStandardOutput();

        stream.ShouldBe(testTerminal.StandardOutputStream);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_open_standard_error()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Stream stream = Terminal.OpenStandardError();

        stream.ShouldBe(testTerminal.StandardErrorStream);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_in_reader()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        TextReader textReader = Terminal.In;

        textReader.ShouldBe(testTerminal.In);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_out_writer()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        TextWriter textWriter = Terminal.Out;

        textWriter.ShouldBe(testTerminal.Out);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_error_writer()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        TextWriter textWriter = Terminal.Error;

        textWriter.ShouldBe(testTerminal.Error);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_set_in_reader()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;
      StringReader stringReader = new("test");

      try
      {
        Terminal.SetIn(stringReader);

        testTerminal.In.ShouldBe(stringReader);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_set_out_writer()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;
      StringWriter stringWriter = new();

      try
      {
        Terminal.SetOut(stringWriter);

        testTerminal.Out.ShouldBe(stringWriter);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_set_error_writer()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;
      StringWriter stringWriter = new();

      try
      {
        Terminal.SetError(stringWriter);

        testTerminal.Error.ShouldBe(stringWriter);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_input_encoding()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { InputEncoding = Encoding.ASCII };
      Terminal.Instance = testTerminal;

      try
      {
        Encoding encoding = Terminal.InputEncoding;

        encoding.ShouldBe(Encoding.ASCII);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_set_input_encoding()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.InputEncoding = Encoding.Unicode;

        testTerminal.InputEncoding.ShouldBe(Encoding.Unicode);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_output_encoding()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { OutputEncoding = Encoding.UTF32 };
      Terminal.Instance = testTerminal;

      try
      {
        Encoding encoding = Terminal.OutputEncoding;

        encoding.ShouldBe(Encoding.UTF32);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_set_output_encoding()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.OutputEncoding = Encoding.Latin1;

        testTerminal.OutputEncoding.ShouldBe(Encoding.Latin1);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_is_input_redirected()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { IsInputRedirected = true };
      Terminal.Instance = testTerminal;

      try
      {
        bool redirected = Terminal.IsInputRedirected;

        redirected.ShouldBeTrue();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_is_output_redirected()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { IsOutputRedirected = true };
      Terminal.Instance = testTerminal;

      try
      {
        bool redirected = Terminal.IsOutputRedirected;

        redirected.ShouldBeTrue();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_is_error_redirected()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { IsErrorRedirected = true };
      Terminal.Instance = testTerminal;

      try
      {
        bool redirected = Terminal.IsErrorRedirected;

        redirected.ShouldBeTrue();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_read_character()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;
      testTerminal.QueueKeys("abc");

      try
      {
        int ch = Terminal.Read();

        ch.ShouldBe('a');
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_read_key_without_intercept()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;
      testTerminal.QueueKey(ConsoleKey.Enter);

      try
      {
        ConsoleKeyInfo consoleKeyInfo = Terminal.ReadKey();

        consoleKeyInfo.Key.ShouldBe(ConsoleKey.Enter);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

  }
}
