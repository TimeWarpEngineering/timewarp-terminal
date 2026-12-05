#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test IConsole rich input APIs (Read, ReadKey)
#endregion
#pragma warning disable CA1859 // Intentionally testing interface access

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.RichInput
{

  [TestTag("IConsole")]
  [TestTag("Input")]
  public class ConsoleReadBasicTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<ConsoleReadBasicTests>();

    public static async Task Should_return_single_character_from_queue()
    {
      // Arrange
      using TestConsole testConsole = new();
      testConsole.QueueCharacters("A");

      // Act
      int result = testConsole.Read();

      // Assert
      result.ShouldBe('A');

      await Task.CompletedTask;
    }

    public static async Task Should_return_negative_one_when_queue_empty()
    {
      // Arrange
      using TestConsole testConsole = new();

      // Act
      int result = testConsole.Read();

      // Assert
      result.ShouldBe(-1);

      await Task.CompletedTask;
    }

    public static async Task Should_return_characters_in_fifo_order()
    {
      // Arrange
      using TestConsole testConsole = new();
      testConsole.QueueCharacters("ABC");

      // Act & Assert
      testConsole.Read().ShouldBe('A');
      testConsole.Read().ShouldBe('B');
      testConsole.Read().ShouldBe('C');
      testConsole.Read().ShouldBe(-1);

      await Task.CompletedTask;
    }

    public static async Task Should_declare_readkey_on_iterminal_not_iconsole()
    {
      // ReadKey is interactive-terminal functionality; it moved from IConsole to
      // ITerminal for 1.0 so stream-oriented consoles are not forced to throw.
      typeof(IConsole).GetMethod("ReadKey", Type.EmptyTypes).ShouldBeNull();
      typeof(ITerminal).GetMethod("ReadKey", Type.EmptyTypes).ShouldNotBeNull();

      await Task.CompletedTask;
    }

    public static async Task Should_access_read_via_iconsole_interface()
    {
      // Arrange
      using TestConsole testConsole = new();
      IConsole iconsole = testConsole;
      testConsole.QueueCharacters("X");

      // Act
      int result = iconsole.Read();

      // Assert
      result.ShouldBe('X');

      await Task.CompletedTask;
    }

    public static async Task Should_read_constructor_input_when_character_queue_empty()
    {
      // Arrange
      using TestConsole testConsole = new("abc");

      // Act & Assert
      testConsole.Read().ShouldBe('a');
      testConsole.Read().ShouldBe('b');
      testConsole.Read().ShouldBe('c');
      testConsole.Read().ShouldBe(-1);

      await Task.CompletedTask;
    }

    public static async Task Should_interleave_read_with_readline_on_constructor_input()
    {
      // Arrange
      using TestConsole testConsole = new("abc\ndef");

      // Act & Assert
      testConsole.Read().ShouldBe('a');
      testConsole.ReadLine().ShouldBe("bc");
      testConsole.ReadLine().ShouldBe("def");
      testConsole.Read().ShouldBe(-1);

      await Task.CompletedTask;
    }

    public static async Task Should_prefer_character_queue_over_constructor_input_on_read()
    {
      // Arrange
      using TestConsole testConsole = new("y");
      testConsole.QueueCharacters("x");

      // Act & Assert
      testConsole.Read().ShouldBe('x');
      testConsole.Read().ShouldBe('y');
      testConsole.Read().ShouldBe(-1);

      await Task.CompletedTask;
    }
  }

  [TestTag("ITerminal")]
  [TestTag("Input")]
  public class TerminalReadBasicTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalReadBasicTests>();

    public static async Task Should_return_character_from_key_queue()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.QueueKeys("H");

      // Act
      int result = testTerminal.Read();

      // Assert
      result.ShouldBe('H');

      await Task.CompletedTask;
    }

    public static async Task Should_return_negative_one_when_key_queue_empty()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      int result = testTerminal.Read();

      // Assert
      result.ShouldBe(-1);

      await Task.CompletedTask;
    }

    public static async Task Should_return_characters_from_queued_keys_in_order()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.QueueKeys("abc");

      // Act & Assert
      testTerminal.Read().ShouldBe('a');
      testTerminal.Read().ShouldBe('b');
      testTerminal.Read().ShouldBe('c');
      testTerminal.Read().ShouldBe(-1);

      await Task.CompletedTask;
    }

    public static async Task Should_read_key_without_intercept_parameter()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.Enter);

      // Act
      ConsoleKeyInfo consoleKeyInfo = testTerminal.ReadKey();

      // Assert
      consoleKeyInfo.Key.ShouldBe(ConsoleKey.Enter);

      await Task.CompletedTask;
    }

    public static async Task Should_read_key_with_intercept_true()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.Tab);

      // Act
      ConsoleKeyInfo consoleKeyInfo = testTerminal.ReadKey(true);

      // Assert
      consoleKeyInfo.Key.ShouldBe(ConsoleKey.Tab);

      await Task.CompletedTask;
    }

    public static async Task Should_read_key_with_intercept_false()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.Escape);

      // Act
      ConsoleKeyInfo consoleKeyInfo = testTerminal.ReadKey(false);

      // Assert
      consoleKeyInfo.Key.ShouldBe(ConsoleKey.Escape);

      await Task.CompletedTask;
    }

    public static async Task Should_access_read_via_iconsole_interface()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      IConsole iconsole = testTerminal;
      testTerminal.QueueKeys("Z");

      // Act
      int result = iconsole.Read();

      // Assert
      result.ShouldBe('Z');

      await Task.CompletedTask;
    }

    public static async Task Should_access_readkey_via_iterminal_interface()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      ITerminal iterminal = testTerminal;
      testTerminal.QueueKey(ConsoleKey.Spacebar);

      // Act
      ConsoleKeyInfo consoleKeyInfo = iterminal.ReadKey();

      // Assert
      consoleKeyInfo.Key.ShouldBe(ConsoleKey.Spacebar);

      await Task.CompletedTask;
    }

    public static async Task Should_dequeue_key_on_read()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.A);
      testTerminal.QueueKey(ConsoleKey.B);

      // Act
      ConsoleKeyInfo firstConsoleKeyInfo = testTerminal.ReadKey();
      ConsoleKeyInfo secondConsoleKeyInfo = testTerminal.ReadKey();

      // Assert
      firstConsoleKeyInfo.Key.ShouldBe(ConsoleKey.A);
      secondConsoleKeyInfo.Key.ShouldBe(ConsoleKey.B);

      await Task.CompletedTask;
    }

    public static async Task Should_return_key_char_from_read()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.QueueKeys("X");

      // Act
      int result = testTerminal.Read();

      // Assert
      result.ShouldBe('X');

      await Task.CompletedTask;
    }

    public static async Task Should_read_constructor_input_when_key_queue_empty()
    {
      // Arrange
      using TestTerminal testTerminal = new("abc");

      // Act & Assert
      testTerminal.Read().ShouldBe('a');
      testTerminal.Read().ShouldBe('b');
      testTerminal.Read().ShouldBe('c');
      testTerminal.Read().ShouldBe(-1);

      await Task.CompletedTask;
    }

    public static async Task Should_interleave_read_with_readline_on_constructor_input()
    {
      // Arrange
      using TestTerminal testTerminal = new("abc\ndef");

      // Act & Assert
      testTerminal.Read().ShouldBe('a');
      testTerminal.ReadLine().ShouldBe("bc");
      testTerminal.ReadLine().ShouldBe("def");
      testTerminal.Read().ShouldBe(-1);

      await Task.CompletedTask;
    }

    public static async Task Should_prefer_key_queue_over_constructor_input_on_read()
    {
      // Arrange
      using TestTerminal testTerminal = new("y");
      testTerminal.QueueKeys("x");

      // Act & Assert
      testTerminal.Read().ShouldBe('x');
      testTerminal.Read().ShouldBe('y');
      testTerminal.Read().ShouldBe(-1);

      await Task.CompletedTask;
    }

    public static async Task Should_produce_uppercase_key_char_when_queue_key_shift()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.A, shift: true);

      // Act
      ConsoleKeyInfo consoleKeyInfo = testTerminal.ReadKey();

      // Assert
      consoleKeyInfo.Key.ShouldBe(ConsoleKey.A);
      consoleKeyInfo.KeyChar.ShouldBe('A');
      consoleKeyInfo.Modifiers.ShouldBe(ConsoleModifiers.Shift);

      await Task.CompletedTask;
    }

    public static async Task Should_produce_control_char_when_queue_key_ctrl()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.C, ctrl: true);

      // Act
      ConsoleKeyInfo consoleKeyInfo = testTerminal.ReadKey();

      // Assert
      consoleKeyInfo.Key.ShouldBe(ConsoleKey.C);
      consoleKeyInfo.KeyChar.ShouldBe('\u0003');
      consoleKeyInfo.Modifiers.ShouldBe(ConsoleModifiers.Control);

      await Task.CompletedTask;
    }

    public static async Task Should_set_shift_flag_when_queue_keys_uppercase()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.QueueKeys("Ab");

      // Act
      ConsoleKeyInfo upperConsoleKeyInfo = testTerminal.ReadKey();
      ConsoleKeyInfo lowerConsoleKeyInfo = testTerminal.ReadKey();

      // Assert
      upperConsoleKeyInfo.Key.ShouldBe(ConsoleKey.A);
      upperConsoleKeyInfo.KeyChar.ShouldBe('A');
      upperConsoleKeyInfo.Modifiers.ShouldBe(ConsoleModifiers.Shift);
      lowerConsoleKeyInfo.Key.ShouldBe(ConsoleKey.B);
      lowerConsoleKeyInfo.KeyChar.ShouldBe('b');
      lowerConsoleKeyInfo.Modifiers.ShouldBe((ConsoleModifiers)0);

      await Task.CompletedTask;
    }

    public static async Task Should_set_shift_flag_when_readkey_synthesizes_constructor_uppercase()
    {
      // Arrange
      using TestTerminal testTerminal = new("Ab");

      // Act
      ConsoleKeyInfo upperConsoleKeyInfo = testTerminal.ReadKey();
      ConsoleKeyInfo lowerConsoleKeyInfo = testTerminal.ReadKey();

      // Assert
      upperConsoleKeyInfo.Key.ShouldBe(ConsoleKey.A);
      upperConsoleKeyInfo.KeyChar.ShouldBe('A');
      upperConsoleKeyInfo.Modifiers.ShouldBe(ConsoleModifiers.Shift);
      lowerConsoleKeyInfo.Key.ShouldBe(ConsoleKey.B);
      lowerConsoleKeyInfo.KeyChar.ShouldBe('b');
      lowerConsoleKeyInfo.Modifiers.ShouldBe((ConsoleModifiers)0);

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.RichInput
#endregion
