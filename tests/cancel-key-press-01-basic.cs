#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Tests for CancelKeyPress event on the static Terminal facade
#endregion
#pragma warning disable CA1508 // Avoid dead conditional code

// Test static Terminal facade forwards CancelKeyPress add/remove to the current Instance
ITerminal terminal = Terminal.Instance;
using TestTerminal facadeTestTerminal = new();
bool staticEventRaised = false;
ConsoleSpecialKey staticConsoleSpecialKey = ConsoleSpecialKey.ControlBreak;

try
{
  Terminal.Instance = facadeTestTerminal;

  // Subscribe via the static facade; the facade forwarder is attached to the instance
  Terminal.CancelKeyPress += StaticHandler;
  facadeTestTerminal.SimulateCancelKeyPress(ConsoleSpecialKey.ControlC);

  if (!staticEventRaised || staticConsoleSpecialKey != ConsoleSpecialKey.ControlC)
  {
    Console.WriteLine("❌ FAILED: Static facade add did not forward to Instance");
    return 1;
  }

  Console.WriteLine("✓ Static Terminal.CancelKeyPress add forwards to Instance");

  // Unsubscribe via the static facade; the facade forwarder is detached from the instance
  Terminal.CancelKeyPress -= StaticHandler;
  staticEventRaised = false;
  facadeTestTerminal.SimulateCancelKeyPress();

  if (staticEventRaised)
  {
    Console.WriteLine("❌ FAILED: Static facade remove did not forward to Instance");
    return 1;
  }

  Console.WriteLine("✓ Static Terminal.CancelKeyPress remove forwards to Instance");
}
finally
{
  Terminal.CancelKeyPress -= StaticHandler;
  Terminal.Instance = terminal;
}

// Process-global Instance assignment moves the facade forwarder
using TestTerminal firstTestTerminal = new();
using TestTerminal secondTestTerminal = new();
bool reboundRaised = false;

try
{
  Terminal.Instance = firstTestTerminal;
  Terminal.CancelKeyPress += ReboundHandler;
  Terminal.Instance = secondTestTerminal;

  secondTestTerminal.SimulateCancelKeyPress();
  if (!reboundRaised)
  {
    Console.WriteLine("❌ FAILED: Forwarder did not follow process-global Instance assignment");
    return 1;
  }

  reboundRaised = false;
  firstTestTerminal.SimulateCancelKeyPress();
  if (reboundRaised)
  {
    Console.WriteLine("❌ FAILED: Forwarder remained on the previous Instance after reassignment");
    return 1;
  }

  Console.WriteLine("✓ Static Terminal.CancelKeyPress forwarder follows Instance assignment");
}
finally
{
  Terminal.CancelKeyPress -= ReboundHandler;
  Terminal.Instance = terminal;
}

// Subscribe inside Use, unsubscribe after the scope ends — must not leak on the test terminal
using TestTerminal scopedTestTerminal = new();
bool scopedRaised = false;

try
{
  using (TestTerminalContext.Use(scopedTestTerminal))
  {
    Terminal.CancelKeyPress += ScopedHandler;
    scopedTestTerminal.SimulateCancelKeyPress();
    if (!scopedRaised)
    {
      Console.WriteLine("❌ FAILED: Subscribe inside Use did not attach to the scoped terminal");
      return 1;
    }
  }

  Terminal.CancelKeyPress -= ScopedHandler;
  scopedRaised = false;
  scopedTestTerminal.SimulateCancelKeyPress();
  if (scopedRaised)
  {
    Console.WriteLine("❌ FAILED: Unsubscribe after Use leaked the handler on the test terminal");
    return 1;
  }

  Console.WriteLine("✓ Static Terminal.CancelKeyPress unsubscribe after Use does not leak");
}
finally
{
  Terminal.CancelKeyPress -= ScopedHandler;
}

// Process-global Instance assignment inside Use rebinds to the assigned field, not Current
using TestTerminal useScopeTestTerminal = new();
using TestTerminal assignedTestTerminal = new();
bool assignedRaised = false;

try
{
  using (TestTerminalContext.Use(useScopeTestTerminal))
  {
    Terminal.CancelKeyPress += AssignedHandler;
    Terminal.Instance = assignedTestTerminal;

    assignedTestTerminal.SimulateCancelKeyPress();
    if (!assignedRaised)
    {
      Console.WriteLine("❌ FAILED: Forwarder did not follow process-global Instance assignment inside Use");
      return 1;
    }

    assignedRaised = false;
    useScopeTestTerminal.SimulateCancelKeyPress();
    if (assignedRaised)
    {
      Console.WriteLine("❌ FAILED: Forwarder stayed on the Use-scoped terminal after Instance assignment");
      return 1;
    }
  }

  assignedRaised = false;
  assignedTestTerminal.SimulateCancelKeyPress();
  if (!assignedRaised)
  {
    Console.WriteLine("❌ FAILED: Forwarder left the process-global Instance after Use ended");
    return 1;
  }

  Console.WriteLine("✓ Static Terminal.CancelKeyPress assignment inside Use follows process-global Instance");
}
finally
{
  Terminal.CancelKeyPress -= AssignedHandler;
  Terminal.Instance = terminal;
}

Console.WriteLine("\n🧪 All static CancelKeyPress tests passed!");

return 0;

void StaticHandler(object? sender, ConsoleCancelEventArgs consoleCancelEventArgs)
{
  staticEventRaised = true;
  staticConsoleSpecialKey = consoleCancelEventArgs.SpecialKey;
}

void ReboundHandler(object? sender, ConsoleCancelEventArgs consoleCancelEventArgs)
{
  reboundRaised = true;
}

void ScopedHandler(object? sender, ConsoleCancelEventArgs consoleCancelEventArgs)
{
  scopedRaised = true;
}

void AssignedHandler(object? sender, ConsoleCancelEventArgs consoleCancelEventArgs)
{
  assignedRaised = true;
}
#endregion
