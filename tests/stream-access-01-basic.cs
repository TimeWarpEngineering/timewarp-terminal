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

    public static async Task Should_chain_console_writes_on_the_same_terminal()
    {
      using TestTerminal testTerminal = new();
      static IConsole WriteLines(IConsole console)
        => console.Write("one").WriteLine(" two").WriteErrorLine("first")
          .WriteErrorLine().WriteErrorLine("second");

      WriteLines(testTerminal).ShouldBeSameAs(testTerminal);

      testTerminal.Output.ShouldBe("one two" + Environment.NewLine);
      testTerminal.GetErrorLines().ShouldBe(["first", "second"]);

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.StreamAccess
#endregion
