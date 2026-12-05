#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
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

    // ========== Stream Access Tests (IConsole - task 020-001) ==========

    public static async Task Should_open_standard_input()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Stream stream = Terminal.OpenStandardInput();

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Stream stream = Terminal.OpenStandardOutput();

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Stream stream = Terminal.OpenStandardError();

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        TextReader textReader = Terminal.In;

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        TextWriter textWriter = Terminal.Out;

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        TextWriter textWriter = Terminal.Error;

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;
      StringReader stringReader = new("test");

      try
      {
        // Act
        Terminal.SetIn(stringReader);

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;
      StringWriter stringWriter = new();

      try
      {
        // Act
        Terminal.SetOut(stringWriter);

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;
      StringWriter stringWriter = new();

      try
      {
        // Act
        Terminal.SetError(stringWriter);

        // Assert
        testTerminal.Error.ShouldBe(stringWriter);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    // ========== Encoding Tests (IConsole - task 020-002) ==========

    public static async Task Should_get_input_encoding()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { InputEncoding = Encoding.ASCII };
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Encoding encoding = Terminal.InputEncoding;

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Terminal.InputEncoding = Encoding.Unicode;

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { OutputEncoding = Encoding.UTF32 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Encoding encoding = Terminal.OutputEncoding;

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Terminal.OutputEncoding = Encoding.Latin1;

        // Assert
        testTerminal.OutputEncoding.ShouldBe(Encoding.Latin1);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    // ========== Redirection Tests (IConsole - task 020-002) ==========

    public static async Task Should_get_is_input_redirected()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { IsInputRedirected = true };
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        bool redirected = Terminal.IsInputRedirected;

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { IsOutputRedirected = true };
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        bool redirected = Terminal.IsOutputRedirected;

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { IsErrorRedirected = true };
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        bool redirected = Terminal.IsErrorRedirected;

        // Assert
        redirected.ShouldBeTrue();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    // ========== Rich Input Tests (IConsole - task 020-003) ==========

    public static async Task Should_read_character()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;
      testTerminal.QueueKeys("abc");

      try
      {
        // Act
        int ch = Terminal.Read();

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;
      testTerminal.QueueKey(ConsoleKey.Enter);

      try
      {
        // Act
        ConsoleKeyInfo consoleKeyInfo = Terminal.ReadKey();

        // Assert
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
#endregion
