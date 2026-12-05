#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test IConsole stream access APIs
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.StreamAccess
{

  [TestTag("IConsole")]
  [TestTag("Stream")]
  public class ConsoleStreamAccessTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<ConsoleStreamAccessTests>();

    public static async Task Should_return_stream_from_open_standard_input_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();

      // Act
      Stream stream = testConsole.OpenStandardInput();

      // Assert
      stream.ShouldNotBeNull();
      stream.ShouldBeSameAs(testConsole.StandardInputStream);

      await Task.CompletedTask;
    }

    public static async Task Should_return_stream_from_open_standard_output_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();

      // Act
      Stream stream = testConsole.OpenStandardOutput();

      // Assert
      stream.ShouldNotBeNull();
      stream.ShouldBeSameAs(testConsole.StandardOutputStream);

      await Task.CompletedTask;
    }

    public static async Task Should_return_stream_from_open_standard_error_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();

      // Act
      Stream stream = testConsole.OpenStandardError();

      // Assert
      stream.ShouldNotBeNull();
      stream.ShouldBeSameAs(testConsole.StandardErrorStream);

      await Task.CompletedTask;
    }

    public static async Task Should_return_text_reader_from_in_property_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();

      // Act
      TextReader textReader = testConsole.In;

      // Assert
      textReader.ShouldNotBeNull();

      await Task.CompletedTask;
    }

    public static async Task Should_return_text_writer_from_out_property_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();

      // Act
      TextWriter textWriter = testConsole.Out;

      // Assert
      textWriter.ShouldNotBeNull();

      await Task.CompletedTask;
    }

    public static async Task Should_return_text_writer_from_error_property_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();

      // Act
      TextWriter textWriter = testConsole.Error;

      // Assert
      textWriter.ShouldNotBeNull();

      await Task.CompletedTask;
    }

    public static async Task Should_set_in_reader_via_set_in_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();
      StringReader stringReader = new("test input");

      // Act
      testConsole.SetIn(stringReader);

      // Assert
      testConsole.In.ShouldBeSameAs(stringReader);

      await Task.CompletedTask;
    }

    public static async Task Should_set_out_writer_via_set_out_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();
      StringWriter stringWriter = new();

      // Act
      testConsole.SetOut(stringWriter);

      // Assert
      testConsole.Out.ShouldBeSameAs(stringWriter);

      await Task.CompletedTask;
    }

    public static async Task Should_set_error_writer_via_set_error_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();
      StringWriter stringWriter = new();

      // Act
      testConsole.SetError(stringWriter);

      // Assert
      testConsole.Error.ShouldBeSameAs(stringWriter);

      await Task.CompletedTask;
    }

    public static async Task Should_allow_custom_standard_input_stream_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();
      MemoryStream memoryStream = new();

      // Act
      testConsole.StandardInputStream = memoryStream;
      Stream stream = testConsole.OpenStandardInput();

      // Assert
      stream.ShouldBeSameAs(memoryStream);

      await Task.CompletedTask;
    }

    public static async Task Should_allow_custom_standard_output_stream_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();
      MemoryStream memoryStream = new();

      // Act
      testConsole.StandardOutputStream = memoryStream;
      Stream stream = testConsole.OpenStandardOutput();

      // Assert
      stream.ShouldBeSameAs(memoryStream);

      await Task.CompletedTask;
    }

    public static async Task Should_allow_custom_standard_error_stream_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();
      MemoryStream memoryStream = new();

      // Act
      testConsole.StandardErrorStream = memoryStream;
      Stream stream = testConsole.OpenStandardError();

      // Assert
      stream.ShouldBeSameAs(memoryStream);

      await Task.CompletedTask;
    }

    public static async Task Should_not_dispose_consumer_assigned_standard_output_stream_in_test_console()
    {
      // Arrange
      TestConsole testConsole = new();
      using MemoryStream memoryStream = new();
      testConsole.StandardOutputStream = memoryStream;

      // Act
      testConsole.Dispose();

      // Assert - consumer-assigned stream must remain usable after TestConsole.Dispose
      memoryStream.WriteByte(0x41);
      memoryStream.Length.ShouldBe(1L);

      await Task.CompletedTask;
    }

    public static async Task Should_write_to_set_out_writer_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();
      using StringWriter stringWriter = new();
      testConsole.SetOut(stringWriter);

      // Act
      await testConsole.WriteLineAsync("hello-out");

      // Assert
      stringWriter.ToString().ShouldContain("hello-out");
      testConsole.Output.ShouldContain("hello-out");

      await Task.CompletedTask;
    }

    public static async Task Should_write_error_to_set_error_writer_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();
      using StringWriter stringWriter = new();
      testConsole.SetError(stringWriter);

      // Act
      await testConsole.WriteErrorLineAsync("hello-err");

      // Assert
      stringWriter.ToString().ShouldContain("hello-err");
      testConsole.ErrorOutput.ShouldContain("hello-err");

      await Task.CompletedTask;
    }

    public static async Task Should_read_line_from_set_in_reader_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new("constructor");
      testConsole.SetIn(new StringReader("redirected"));

      // Act
      string? line = testConsole.ReadLine();

      // Assert
      line.ShouldBe("redirected");

      await Task.CompletedTask;
    }

    public static async Task Should_read_from_set_in_reader_in_test_console()
    {
      // Arrange
      using TestConsole testConsole = new();
      testConsole.SetIn(new StringReader("Z"));

      // Act
      int result = testConsole.Read();

      // Assert
      result.ShouldBe('Z');

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.StreamAccess
#endregion
