#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test Terminal static facade class - Operations
#endregion
// CA1849: We deliberately test sync methods in async test methods
// IDE0008: Allow var for brevity in tests
#pragma warning disable CA1849, IDE0008

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TerminalStaticOperations
{

  [TestTag("Terminal")]
  public class TerminalStaticOperationTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalStaticOperationTests>();

    public static async Task Should_clear_terminal()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;
      Terminal.WriteLine("Some content");

      try
      {
        // Act
        Terminal.Clear();

        // Assert - TestTerminal writes [CLEAR] marker
        testTerminal.Output.ShouldContain("[CLEAR]");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_set_cursor_position()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Terminal.SetCursorPosition(10, 5);

        // Assert
        (int left, int top) = testTerminal.GetCursorPosition();
        left.ShouldBe(10);
        top.ShouldBe(5);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_get_cursor_position()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      Terminal.Instance = testTerminal;
      testTerminal.SetCursorPosition(15, 20);

      try
      {
        // Act
        (int left, int top) = Terminal.GetCursorPosition();

        // Assert
        left.ShouldBe(15);
        top.ShouldBe(20);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_read_line_from_instance()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new("user input");
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        string? result = Terminal.ReadLine();

        // Assert
        result.ShouldBe("user input");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_read_key_from_instance()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      testTerminal.QueueKeyInfo(new ConsoleKeyInfo('A', ConsoleKey.A, false, false, false));
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        ConsoleKeyInfo consoleKeyInfo = Terminal.ReadKey();

        // Assert
        consoleKeyInfo.Key.ShouldBe(ConsoleKey.A);
        consoleKeyInfo.KeyChar.ShouldBe('A');
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_read_key_with_intercept()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      testTerminal.QueueKeyInfo(new ConsoleKeyInfo('B', ConsoleKey.B, false, false, false));
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        ConsoleKeyInfo consoleKeyInfo = Terminal.ReadKey(intercept: true);

        // Assert
        consoleKeyInfo.Key.ShouldBe(ConsoleKey.B);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_return_null_when_readline_has_no_input()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new(); // Empty input
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        string? result = Terminal.ReadLine();

        // Assert
        result.ShouldBeNull();
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.TerminalStaticOperations
#endregion
