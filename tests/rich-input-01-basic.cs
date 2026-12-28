#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test IConsole rich input APIs (Read, ReadKey)
#endregion

#region Design
// ReadKey requires an interactive ITerminal. Stream-only consoles need no keyboard.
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

    public static async Task Should_declare_readkey_on_iterminal_not_iconsole()
    {
      typeof(IConsole).GetMethod("ReadKey", Type.EmptyTypes).ShouldBeNull();
      typeof(ITerminal).GetMethod("ReadKey", Type.EmptyTypes).ShouldNotBeNull();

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
      using TestTerminal testTerminal = new();
      testTerminal.QueueKeys("H");

      int result = testTerminal.Read();

      result.ShouldBe('H');

      await Task.CompletedTask;
    }

    public static async Task Should_return_negative_one_when_key_queue_empty()
    {
      using TestTerminal testTerminal = new();

      int result = testTerminal.Read();

      result.ShouldBe(-1);

      await Task.CompletedTask;
    }

    public static async Task Should_return_characters_from_queued_keys_in_order()
    {
      using TestTerminal testTerminal = new();
      testTerminal.QueueKeys("abc");

      testTerminal.Read().ShouldBe('a');
      testTerminal.Read().ShouldBe('b');
      testTerminal.Read().ShouldBe('c');
      testTerminal.Read().ShouldBe(-1);

      await Task.CompletedTask;
    }

    public static async Task Should_read_key_without_intercept_parameter()
    {
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.Enter);

      ConsoleKeyInfo consoleKeyInfo = testTerminal.ReadKey();

      consoleKeyInfo.Key.ShouldBe(ConsoleKey.Enter);

      await Task.CompletedTask;
    }

    public static async Task Should_read_key_with_intercept_true()
    {
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.Tab);

      ConsoleKeyInfo consoleKeyInfo = testTerminal.ReadKey(true);

      consoleKeyInfo.Key.ShouldBe(ConsoleKey.Tab);

      await Task.CompletedTask;
    }

    public static async Task Should_read_key_with_intercept_false()
    {
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.Escape);

      ConsoleKeyInfo consoleKeyInfo = testTerminal.ReadKey(false);

      consoleKeyInfo.Key.ShouldBe(ConsoleKey.Escape);

      await Task.CompletedTask;
    }

    public static async Task Should_access_read_via_iconsole_interface()
    {
      using TestTerminal testTerminal = new();
      IConsole iconsole = testTerminal;
      testTerminal.QueueKeys("Z");

      int result = iconsole.Read();

      result.ShouldBe('Z');

      await Task.CompletedTask;
    }

    public static async Task Should_access_readkey_via_iterminal_interface()
    {
      using TestTerminal testTerminal = new();
      ITerminal iterminal = testTerminal;
      testTerminal.QueueKey(ConsoleKey.Spacebar);

      ConsoleKeyInfo consoleKeyInfo = iterminal.ReadKey();

      consoleKeyInfo.Key.ShouldBe(ConsoleKey.Spacebar);

      await Task.CompletedTask;
    }

    public static async Task Should_dequeue_key_on_read()
    {
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.A);
      testTerminal.QueueKey(ConsoleKey.B);

      ConsoleKeyInfo firstConsoleKeyInfo = testTerminal.ReadKey();
      ConsoleKeyInfo secondConsoleKeyInfo = testTerminal.ReadKey();

      firstConsoleKeyInfo.Key.ShouldBe(ConsoleKey.A);
      secondConsoleKeyInfo.Key.ShouldBe(ConsoleKey.B);

      await Task.CompletedTask;
    }

    public static async Task Should_return_key_char_from_read()
    {
      using TestTerminal testTerminal = new();
      testTerminal.QueueKeys("X");

      int result = testTerminal.Read();

      result.ShouldBe('X');

      await Task.CompletedTask;
    }

    public static async Task Should_read_constructor_input_when_key_queue_empty()
    {
      using TestTerminal testTerminal = new("abc");

      testTerminal.Read().ShouldBe('a');
      testTerminal.Read().ShouldBe('b');
      testTerminal.Read().ShouldBe('c');
      testTerminal.Read().ShouldBe(-1);

      await Task.CompletedTask;
    }

    public static async Task Should_interleave_read_with_readline_on_constructor_input()
    {
      using TestTerminal testTerminal = new("abc\ndef");

      testTerminal.Read().ShouldBe('a');
      testTerminal.ReadLine().ShouldBe("bc");
      testTerminal.ReadLine().ShouldBe("def");
      testTerminal.Read().ShouldBe(-1);

      await Task.CompletedTask;
    }

    public static async Task Should_read_remaining_keys_before_next_input_line()
    {
      using TestTerminal testTerminal = new("ab\ncd");

      testTerminal.ReadKey().KeyChar.ShouldBe('a');
      testTerminal.ReadLine().ShouldBe("b");
      testTerminal.ReadLine().ShouldBe("cd");
      testTerminal.ReadLine().ShouldBeNull();

      await Task.CompletedTask;
    }

    public static async Task Should_read_one_queued_line_at_a_time()
    {
      using TestTerminal testTerminal = new();
      testTerminal.QueueLine("yes");
      testTerminal.QueueLine("");
      testTerminal.QueueKeys("no\r\nlast");

      testTerminal.ReadLine().ShouldBe("yes");
      testTerminal.ReadLine().ShouldBe("");
      testTerminal.ReadLine().ShouldBe("no");
      testTerminal.ReadLine().ShouldBe("last");
      testTerminal.ReadLine().ShouldBeNull();

      await Task.CompletedTask;
    }

    public static async Task Should_complete_partial_queued_line_from_input()
    {
      using TestTerminal testTerminal = new("cd\nef");
      testTerminal.QueueKeys("ab");

      testTerminal.ReadLine().ShouldBe("abcd");
      testTerminal.ReadLine().ShouldBe("ef");

      await Task.CompletedTask;
    }

    public static async Task Should_prefer_key_queue_over_constructor_input_on_read()
    {
      using TestTerminal testTerminal = new("y");
      testTerminal.QueueKeys("x");

      testTerminal.Read().ShouldBe('x');
      testTerminal.Read().ShouldBe('y');
      testTerminal.Read().ShouldBe(-1);

      await Task.CompletedTask;
    }

    public static async Task Should_produce_uppercase_key_char_when_queue_key_shift()
    {
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.A, shift: true);

      ConsoleKeyInfo consoleKeyInfo = testTerminal.ReadKey();

      consoleKeyInfo.Key.ShouldBe(ConsoleKey.A);
      consoleKeyInfo.KeyChar.ShouldBe('A');
      consoleKeyInfo.Modifiers.ShouldBe(ConsoleModifiers.Shift);

      await Task.CompletedTask;
    }

    public static async Task Should_produce_control_char_when_queue_key_ctrl()
    {
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.C, ctrl: true);

      ConsoleKeyInfo consoleKeyInfo = testTerminal.ReadKey();

      consoleKeyInfo.Key.ShouldBe(ConsoleKey.C);
      consoleKeyInfo.KeyChar.ShouldBe('\u0003');
      consoleKeyInfo.Modifiers.ShouldBe(ConsoleModifiers.Control);

      await Task.CompletedTask;
    }

    public static async Task Should_set_shift_flag_when_queue_keys_uppercase()
    {
      using TestTerminal testTerminal = new();
      testTerminal.QueueKeys("Ab");

      ConsoleKeyInfo upperConsoleKeyInfo = testTerminal.ReadKey();
      ConsoleKeyInfo lowerConsoleKeyInfo = testTerminal.ReadKey();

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
      using TestTerminal testTerminal = new("Ab");

      ConsoleKeyInfo upperConsoleKeyInfo = testTerminal.ReadKey();
      ConsoleKeyInfo lowerConsoleKeyInfo = testTerminal.ReadKey();

      upperConsoleKeyInfo.Key.ShouldBe(ConsoleKey.A);
      upperConsoleKeyInfo.KeyChar.ShouldBe('A');
      upperConsoleKeyInfo.Modifiers.ShouldBe(ConsoleModifiers.Shift);
      lowerConsoleKeyInfo.Key.ShouldBe(ConsoleKey.B);
      lowerConsoleKeyInfo.KeyChar.ShouldBe('b');
      lowerConsoleKeyInfo.Modifiers.ShouldBe((ConsoleModifiers)0);

      await Task.CompletedTask;
    }
  }
}
