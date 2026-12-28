#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Compiles the README plain-Main sample: IConsole and ITerminal writes asserted with TestTerminal.
#endregion

#region Design
// The method bodies match readme.md "Testing a plain Main".
// AppStatus takes IConsole. Greeting takes ITerminal. One TestTerminal is passed to both.
#endregion

#region Design
// CA1849: The README sample calls sync WriteLine.
#endregion
#pragma warning disable CA1849

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.PlainMain
{
  [TestTag("PlainMain")]
  public class PlainMainCaptureTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<PlainMainCaptureTests>();

    public static async Task Should_capture_iconsole_and_iterminal_output()
    {
      using TestTerminal testTerminal = new();

      AppStatus.Write(testTerminal, "ready");
      Greeting.Write(testTerminal, "World");

      testTerminal.OutputContains("ready").ShouldBeTrue();
      testTerminal.OutputContains("Hello, World").ShouldBeTrue();

      await Task.CompletedTask;
    }
  }

  static class AppStatus
  {
    public static void Write(IConsole console, string status)
    {
      console.WriteLine(status);
    }
  }

  static class Greeting
  {
    public static void Write(ITerminal terminal, string name)
    {
      terminal.WriteLine($"Hello, {name}");
    }
  }
}
