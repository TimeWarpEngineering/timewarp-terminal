#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Verify that chained IConsole writes return the same terminal and route output and errors correctly.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.ConsoleWrite
{

  [TestTag("IConsole")]
  [TestTag("Chaining")]
  public class ConsoleWriteChainingTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<ConsoleWriteChainingTests>();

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

} // namespace TimeWarp.Terminal.Tests.Core.ConsoleWrite
#endregion
