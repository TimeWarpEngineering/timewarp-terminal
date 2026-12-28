#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test IConsole encoding and redirection properties
#endregion
using System.Text;

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.ConsoleEncoding
{
  [TestTag("ITerminal")]
  [TestTag("Encoding")]
  public class TerminalEncodingBasicTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalEncodingBasicTests>();

    public static async Task Should_default_input_encoding_to_utf8_in_test_terminal()
    {
      using TestTerminal testTerminal = new();

      testTerminal.InputEncoding.ShouldBe(Encoding.UTF8);

      await Task.CompletedTask;
    }

    public static async Task Should_default_output_encoding_to_utf8_in_test_terminal()
    {
      using TestTerminal testTerminal = new();

      testTerminal.OutputEncoding.ShouldBe(Encoding.UTF8);

      await Task.CompletedTask;
    }

    public static async Task Should_set_input_encoding_in_test_terminal()
    {
      using TestTerminal testTerminal = new();
      Encoding encoding = Encoding.Unicode;

      testTerminal.InputEncoding = encoding;

      testTerminal.InputEncoding.ShouldBe(encoding);

      await Task.CompletedTask;
    }

    public static async Task Should_set_output_encoding_in_test_terminal()
    {
      using TestTerminal testTerminal = new();
      Encoding encoding = Encoding.ASCII;

      testTerminal.OutputEncoding = encoding;

      testTerminal.OutputEncoding.ShouldBe(encoding);

      await Task.CompletedTask;
    }

    public static async Task Should_default_is_input_redirected_to_false_in_test_terminal()
    {
      using TestTerminal testTerminal = new();

      testTerminal.IsInputRedirected.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_default_is_output_redirected_to_false_in_test_terminal()
    {
      using TestTerminal testTerminal = new();

      testTerminal.IsOutputRedirected.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_default_is_error_redirected_to_false_in_test_terminal()
    {
      using TestTerminal testTerminal = new();

      testTerminal.IsErrorRedirected.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_set_is_input_redirected_in_test_terminal()
    {
      using TestTerminal testTerminal = new();

      testTerminal.IsInputRedirected = true;

      testTerminal.IsInputRedirected.ShouldBeTrue();

      await Task.CompletedTask;
    }

    public static async Task Should_set_is_output_redirected_in_test_terminal()
    {
      using TestTerminal testTerminal = new();

      testTerminal.IsOutputRedirected = true;

      testTerminal.IsOutputRedirected.ShouldBeTrue();

      await Task.CompletedTask;
    }

    public static async Task Should_set_is_error_redirected_in_test_terminal()
    {
      using TestTerminal testTerminal = new();

      testTerminal.IsErrorRedirected = true;

      testTerminal.IsErrorRedirected.ShouldBeTrue();

      await Task.CompletedTask;
    }

    public static async Task Should_access_encoding_via_iconsole_interface()
    {
      using TestTerminal testTerminal = new();
#pragma warning disable CA1859 // Intentionally testing IConsole interface access
      IConsole console = testTerminal;
#pragma warning restore CA1859
      Encoding encoding = Encoding.UTF32;

      console.InputEncoding = encoding;
      console.OutputEncoding = encoding;

      console.InputEncoding.ShouldBe(encoding);
      console.OutputEncoding.ShouldBe(encoding);

      await Task.CompletedTask;
    }

    public static async Task Should_access_redirection_via_iconsole_interface()
    {
      using TestTerminal testTerminal = new();
#pragma warning disable CA1859 // Intentionally testing IConsole interface access
      IConsole console = testTerminal;
#pragma warning restore CA1859

      console.IsInputRedirected.ShouldBeFalse();
      console.IsOutputRedirected.ShouldBeFalse();
      console.IsErrorRedirected.ShouldBeFalse();

      console.ShouldBeAssignableTo<IConsole>();

      await Task.CompletedTask;
    }
  }
}
