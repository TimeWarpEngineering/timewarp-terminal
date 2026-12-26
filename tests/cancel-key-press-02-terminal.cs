#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Verify ITerminal.CancelKeyPress using simulated console signals.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.CancelKeyPress
{

  [TestTag("ITerminal")]
  public class TerminalCancelKeyPressTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalCancelKeyPressTests>();

    public static async Task Should_raise_control_c_with_cancel_initially_false()
    {
      using TestTerminal testTerminal = new();
      ITerminal terminal = testTerminal;
      ConsoleCancelEventArgs? receivedConsoleCancelEventArgs = null;
      terminal.CancelKeyPress += (_, consoleCancelEventArgs) => receivedConsoleCancelEventArgs = consoleCancelEventArgs;

      testTerminal.SimulateCancelKeyPress();

      receivedConsoleCancelEventArgs.ShouldNotBeNull();
      receivedConsoleCancelEventArgs.SpecialKey.ShouldBe(ConsoleSpecialKey.ControlC);
      receivedConsoleCancelEventArgs.Cancel.ShouldBeFalse();
      await Task.CompletedTask;
    }

    public static async Task Should_raise_control_break()
    {
      using TestTerminal testTerminal = new();
      ITerminal terminal = testTerminal;
      ConsoleCancelEventArgs? receivedConsoleCancelEventArgs = null;
      terminal.CancelKeyPress += (_, consoleCancelEventArgs) => receivedConsoleCancelEventArgs = consoleCancelEventArgs;

      testTerminal.SimulateCancelKeyPress(ConsoleSpecialKey.ControlBreak);

      receivedConsoleCancelEventArgs.ShouldNotBeNull();
      receivedConsoleCancelEventArgs.SpecialKey.ShouldBe(ConsoleSpecialKey.ControlBreak);
      await Task.CompletedTask;
    }

    public static async Task Should_stop_delivering_events_after_unsubscribe()
    {
      using TestTerminal testTerminal = new();
      ITerminal terminal = testTerminal;
      int calls = 0;
      ConsoleCancelEventHandler consoleCancelEventHandler = (_, _) => calls++;
      terminal.CancelKeyPress += consoleCancelEventHandler;
      testTerminal.SimulateCancelKeyPress();
      calls.ShouldBe(1);

      terminal.CancelKeyPress -= consoleCancelEventHandler;
      testTerminal.SimulateCancelKeyPress();

      calls.ShouldBe(1);
      await Task.CompletedTask;
    }

    public static async Task Should_allow_simulation_without_a_handler()
    {
      using TestTerminal testTerminal = new();

      Should.NotThrow(() => testTerminal.SimulateCancelKeyPress());
      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.CancelKeyPress
#endregion
