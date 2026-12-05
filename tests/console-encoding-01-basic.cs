#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test IConsole encoding and redirection properties
#endregion
using System.Text;

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.ConsoleEncoding
{

  [TestTag("IConsole")]
  [TestTag("Encoding")]
  public class ConsoleEncodingBasicTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<ConsoleEncodingBasicTests>();

    public static async Task Should_default_input_encoding_to_utf8_in_test_console()
    {
      // Arrange & Act
      using TestConsole testConsole = new();

      // Assert
      testConsole.InputEncoding.ShouldBe(Encoding.UTF8);

      await Task.CompletedTask;
    }

    public static async Task Should_default_output_encoding_to_utf8_in_test_console()
    {
      // Arrange & Act
      using TestConsole testConsole = new();

      // Assert
      testConsole.OutputEncoding.ShouldBe(Encoding.UTF8);

      await Task.CompletedTask;
    }

    public static async Task Should_set_input_encoding_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();
      Encoding encoding = Encoding.Unicode;

      // Act
      testConsole.InputEncoding = encoding;

      // Assert
      testConsole.InputEncoding.ShouldBe(encoding);

      await Task.CompletedTask;
    }

    public static async Task Should_set_output_encoding_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();
      Encoding encoding = Encoding.ASCII;

      // Act
      testConsole.OutputEncoding = encoding;

      // Assert
      testConsole.OutputEncoding.ShouldBe(encoding);

      await Task.CompletedTask;
    }

    public static async Task Should_default_is_input_redirected_to_false_in_test_console()
    {
      // Arrange & Act
      using TestConsole testConsole = new();

      // Assert
      testConsole.IsInputRedirected.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_default_is_output_redirected_to_false_in_test_console()
    {
      // Arrange & Act
      using TestConsole testConsole = new();

      // Assert
      testConsole.IsOutputRedirected.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_default_is_error_redirected_to_false_in_test_console()
    {
      // Arrange & Act
      using TestConsole testConsole = new();

      // Assert
      testConsole.IsErrorRedirected.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_set_is_input_redirected_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();

      // Act
      testConsole.IsInputRedirected = true;

      // Assert
      testConsole.IsInputRedirected.ShouldBeTrue();

      await Task.CompletedTask;
    }

    public static async Task Should_set_is_output_redirected_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();

      // Act
      testConsole.IsOutputRedirected = true;

      // Assert
      testConsole.IsOutputRedirected.ShouldBeTrue();

      await Task.CompletedTask;
    }

    public static async Task Should_set_is_error_redirected_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();

      // Act
      testConsole.IsErrorRedirected = true;

      // Assert
      testConsole.IsErrorRedirected.ShouldBeTrue();

      await Task.CompletedTask;
    }
  }

  [TestTag("ITerminal")]
  [TestTag("Encoding")]
  public class TerminalEncodingBasicTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalEncodingBasicTests>();

    public static async Task Should_default_input_encoding_to_utf8_in_test_terminal()
    {
      // Arrange & Act
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.InputEncoding.ShouldBe(Encoding.UTF8);

      await Task.CompletedTask;
    }

    public static async Task Should_default_output_encoding_to_utf8_in_test_terminal()
    {
      // Arrange & Act
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.OutputEncoding.ShouldBe(Encoding.UTF8);

      await Task.CompletedTask;
    }

    public static async Task Should_set_input_encoding_in_test_terminal()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      Encoding encoding = Encoding.Unicode;

      // Act
      testTerminal.InputEncoding = encoding;

      // Assert
      testTerminal.InputEncoding.ShouldBe(encoding);

      await Task.CompletedTask;
    }

    public static async Task Should_set_output_encoding_in_test_terminal()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      Encoding encoding = Encoding.ASCII;

      // Act
      testTerminal.OutputEncoding = encoding;

      // Assert
      testTerminal.OutputEncoding.ShouldBe(encoding);

      await Task.CompletedTask;
    }

    public static async Task Should_default_is_input_redirected_to_false_in_test_terminal()
    {
      // Arrange & Act
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.IsInputRedirected.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_default_is_output_redirected_to_false_in_test_terminal()
    {
      // Arrange & Act
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.IsOutputRedirected.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_default_is_error_redirected_to_false_in_test_terminal()
    {
      // Arrange & Act
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.IsErrorRedirected.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_set_is_input_redirected_in_test_terminal()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.IsInputRedirected = true;

      // Assert
      testTerminal.IsInputRedirected.ShouldBeTrue();

      await Task.CompletedTask;
    }

    public static async Task Should_set_is_output_redirected_in_test_terminal()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.IsOutputRedirected = true;

      // Assert
      testTerminal.IsOutputRedirected.ShouldBeTrue();

      await Task.CompletedTask;
    }

    public static async Task Should_set_is_error_redirected_in_test_terminal()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.IsErrorRedirected = true;

      // Assert
      testTerminal.IsErrorRedirected.ShouldBeTrue();

      await Task.CompletedTask;
    }

    public static async Task Should_access_encoding_via_iconsole_interface()
    {
      // Arrange
      using TestTerminal testTerminal = new();
#pragma warning disable CA1859 // Intentionally testing IConsole interface access
      IConsole console = testTerminal;
#pragma warning restore CA1859
      Encoding encoding = Encoding.UTF32;

      // Act
      console.InputEncoding = encoding;
      console.OutputEncoding = encoding;

      // Assert
      console.InputEncoding.ShouldBe(encoding);
      console.OutputEncoding.ShouldBe(encoding);

      await Task.CompletedTask;
    }

    public static async Task Should_access_redirection_via_iconsole_interface()
    {
      // Arrange
      using TestTerminal testTerminal = new();
#pragma warning disable CA1859 // Intentionally testing IConsole interface access
      IConsole console = testTerminal;
#pragma warning restore CA1859

      // Act
      console.IsInputRedirected.ShouldBeFalse();
      console.IsOutputRedirected.ShouldBeFalse();
      console.IsErrorRedirected.ShouldBeFalse();

      // Assert - properties are accessible via IConsole interface
      console.ShouldBeAssignableTo<IConsole>();

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.ConsoleEncoding
#endregion
