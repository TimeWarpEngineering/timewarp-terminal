#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test ITerminal stream access APIs.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.StreamAccess
{
  [TestTag("ITerminal")]
  [TestTag("Stream")]
  public class TerminalStreamAccessTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalStreamAccessTests>();

    public static async Task Should_return_stream_from_open_standard_input_in_test_terminal()
    {
      using TestTerminal testTerminal = new();

      Stream stream = testTerminal.OpenStandardInput();

      stream.ShouldNotBeNull();
      stream.ShouldBeSameAs(testTerminal.StandardInputStream);

      await Task.CompletedTask;
    }

    public static async Task Should_return_stream_from_open_standard_output_in_test_terminal()
    {
      using TestTerminal testTerminal = new();

      Stream stream = testTerminal.OpenStandardOutput();

      stream.ShouldNotBeNull();
      stream.ShouldBeSameAs(testTerminal.StandardOutputStream);

      await Task.CompletedTask;
    }

    public static async Task Should_return_stream_from_open_standard_error_in_test_terminal()
    {
      using TestTerminal testTerminal = new();

      Stream stream = testTerminal.OpenStandardError();

      stream.ShouldNotBeNull();
      stream.ShouldBeSameAs(testTerminal.StandardErrorStream);

      await Task.CompletedTask;
    }

    public static async Task Should_return_text_reader_from_in_property_in_test_terminal()
    {
      using TestTerminal testTerminal = new();

      TextReader textReader = testTerminal.In;

      textReader.ShouldNotBeNull();

      await Task.CompletedTask;
    }

    public static async Task Should_return_text_writer_from_out_property_in_test_terminal()
    {
      using TestTerminal testTerminal = new();

      TextWriter textWriter = testTerminal.Out;

      textWriter.ShouldNotBeNull();

      await Task.CompletedTask;
    }

    public static async Task Should_return_text_writer_from_error_property_in_test_terminal()
    {
      using TestTerminal testTerminal = new();

      TextWriter textWriter = testTerminal.Error;

      textWriter.ShouldNotBeNull();

      await Task.CompletedTask;
    }

    public static async Task Should_set_in_reader_via_set_in_in_test_terminal()
    {
      using TestTerminal testTerminal = new();
      StringReader stringReader = new("test input");

      testTerminal.SetIn(stringReader);

      testTerminal.In.ShouldBeSameAs(stringReader);

      await Task.CompletedTask;
    }

    public static async Task Should_set_out_writer_via_set_out_in_test_terminal()
    {
      using TestTerminal testTerminal = new();
      StringWriter stringWriter = new();

      testTerminal.SetOut(stringWriter);

      testTerminal.Out.ShouldBeSameAs(stringWriter);

      await Task.CompletedTask;
    }

    public static async Task Should_set_error_writer_via_set_error_in_test_terminal()
    {
      using TestTerminal testTerminal = new();
      StringWriter stringWriter = new();

      testTerminal.SetError(stringWriter);

      testTerminal.Error.ShouldBeSameAs(stringWriter);

      await Task.CompletedTask;
    }

    public static async Task Should_allow_custom_standard_input_stream_in_test_terminal()
    {
      using TestTerminal testTerminal = new();
      MemoryStream memoryStream = new();

      testTerminal.StandardInputStream = memoryStream;
      Stream stream = testTerminal.OpenStandardInput();

      stream.ShouldBeSameAs(memoryStream);

      await Task.CompletedTask;
    }

    public static async Task Should_allow_custom_standard_output_stream_in_test_terminal()
    {
      using TestTerminal testTerminal = new();
      MemoryStream memoryStream = new();

      testTerminal.StandardOutputStream = memoryStream;
      Stream stream = testTerminal.OpenStandardOutput();

      stream.ShouldBeSameAs(memoryStream);

      await Task.CompletedTask;
    }

    public static async Task Should_allow_custom_standard_error_stream_in_test_terminal()
    {
      using TestTerminal testTerminal = new();
      MemoryStream memoryStream = new();

      testTerminal.StandardErrorStream = memoryStream;
      Stream stream = testTerminal.OpenStandardError();

      stream.ShouldBeSameAs(memoryStream);

      await Task.CompletedTask;
    }

    public static async Task Should_not_dispose_consumer_assigned_standard_output_stream_in_test_terminal()
    {
      TestTerminal testTerminal = new();
      using MemoryStream memoryStream = new();
      testTerminal.StandardOutputStream = memoryStream;

      testTerminal.Dispose();

      memoryStream.WriteByte(0x41);
      memoryStream.Length.ShouldBe(1L);

      await Task.CompletedTask;
    }

    public static async Task Should_write_to_set_out_writer_in_test_terminal()
    {
      using TestTerminal testTerminal = new();
      using StringWriter stringWriter = new();
      testTerminal.SetOut(stringWriter);

      await testTerminal.WriteLineAsync("hello-out");

      stringWriter.ToString().ShouldContain("hello-out");
      testTerminal.Output.ShouldContain("hello-out");

      await Task.CompletedTask;
    }

    public static async Task Should_write_error_to_set_error_writer_in_test_terminal()
    {
      using TestTerminal testTerminal = new();
      using StringWriter stringWriter = new();
      testTerminal.SetError(stringWriter);

      await testTerminal.WriteErrorLineAsync("hello-err");

      stringWriter.ToString().ShouldContain("hello-err");
      testTerminal.ErrorOutput.ShouldContain("hello-err");

      await Task.CompletedTask;
    }

    public static async Task Should_read_line_from_set_in_reader_in_test_terminal()
    {
      using TestTerminal testTerminal = new("constructor");
      testTerminal.SetIn(new StringReader("redirected"));

      string? line = testTerminal.ReadLine();

      line.ShouldBe("redirected");

      await Task.CompletedTask;
    }

    public static async Task Should_read_from_set_in_reader_in_test_terminal()
    {
      using TestTerminal testTerminal = new();
      testTerminal.SetIn(new StringReader("Z"));

      int result = testTerminal.Read();

      result.ShouldBe('Z');

      await Task.CompletedTask;
    }

    public static async Task Should_access_stream_apis_via_iconsole_interface()
    {
      using TestTerminal testTerminal = new();
#pragma warning disable CA1859 // Intentionally testing IConsole interface access
      IConsole console = testTerminal;
#pragma warning restore CA1859

      Stream inputStream = console.OpenStandardInput();
      Stream outputStream = console.OpenStandardOutput();
      Stream errorStream = console.OpenStandardError();
      TextReader textReader = console.In;
      TextWriter outTextWriter = console.Out;
      TextWriter errorTextWriter = console.Error;

      inputStream.ShouldNotBeNull();
      outputStream.ShouldNotBeNull();
      errorStream.ShouldNotBeNull();
      textReader.ShouldNotBeNull();
      outTextWriter.ShouldNotBeNull();
      errorTextWriter.ShouldNotBeNull();

      await Task.CompletedTask;
    }

    public static async Task Should_set_readers_writers_via_iconsole_interface()
    {
      using TestTerminal testTerminal = new();
#pragma warning disable CA1859 // Intentionally testing IConsole interface access
      IConsole console = testTerminal;
#pragma warning restore CA1859
      StringReader stringReader = new("test");
      StringWriter newOutStringWriter = new();
      StringWriter newErrorStringWriter = new();

      console.SetIn(stringReader);
      console.SetOut(newOutStringWriter);
      console.SetError(newErrorStringWriter);

      console.In.ShouldBeSameAs(stringReader);
      console.Out.ShouldBeSameAs(newOutStringWriter);
      console.Error.ShouldBeSameAs(newErrorStringWriter);

      await Task.CompletedTask;
    }
  }
}
