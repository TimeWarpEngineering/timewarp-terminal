#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Tests for TestTerminalContext integration with Terminal.Instance
#endregion
#pragma warning disable CA1849

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TestTerminalContextIntegration
{

  [TestTag("TestTerminalContext")]
  public class TestTerminalContextIntegrationTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TestTerminalContextIntegrationTests>();

    public static async Task Should_set_terminal_instance_when_context_set()
    {
      // Arrange
      ITerminal terminal = TimeWarp.Terminal.Terminal.Instance;
      using TestTerminal testTerminal = new();

      // Act
      TestTerminalContext.SetCurrent(testTerminal);

      // Assert
      TimeWarp.Terminal.Terminal.Instance.ShouldBe(testTerminal);

      // Cleanup
      TestTerminalContext.ClearCurrent();
      TimeWarp.Terminal.Terminal.Instance = terminal;

      await Task.CompletedTask;
    }

    public static async Task Should_restore_terminal_instance_when_context_cleared()
    {
      // Arrange
      ITerminal terminal = TimeWarp.Terminal.Terminal.Instance;
      using TestTerminal testTerminal = new();
      TestTerminalContext.SetCurrent(testTerminal);

      // Act
      TestTerminalContext.ClearCurrent();

      // Assert
      TimeWarp.Terminal.Terminal.Instance.ShouldBe(terminal);

      await Task.CompletedTask;
    }

    public static async Task Should_restore_terminal_instance_on_dispose()
    {
      // Arrange
      ITerminal terminal = TimeWarp.Terminal.Terminal.Instance;

      // Act
      using (TestTerminal testTerminal = new())
      {
        TestTerminalContext.SetCurrent(testTerminal);
        TimeWarp.Terminal.Terminal.Instance.ShouldBe(testTerminal);
      }

      // Assert - Terminal.Instance should be restored after dispose
      TimeWarp.Terminal.Terminal.Instance.ShouldBe(terminal);

      await Task.CompletedTask;
    }

    public static async Task Should_route_static_terminal_calls_to_test_terminal()
    {
      // Arrange
      ITerminal terminal = TimeWarp.Terminal.Terminal.Instance;
      using TestTerminal testTerminal = new();
      TestTerminalContext.SetCurrent(testTerminal);

      // Act
      TimeWarp.Terminal.Terminal.WriteLine("Hello from static API");

      // Assert
      testTerminal.OutputContains("Hello from static API").ShouldBeTrue();

      // Cleanup
      TestTerminalContext.ClearCurrent();
      TimeWarp.Terminal.Terminal.Instance = terminal;

      await Task.CompletedTask;
    }

    public static async Task Should_provide_terminal_property()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      TestTerminalContext.SetCurrent(testTerminal);

      // Act
      TestTerminal retrievedTestTerminal = TestTerminalContext.Terminal;

      // Assert
      retrievedTestTerminal.ShouldBe(testTerminal);

      // Cleanup
      TestTerminalContext.ClearCurrent();

      await Task.CompletedTask;
    }

    public static async Task Should_throw_when_terminal_accessed_without_context()
    {
      // Arrange - ensure no context
      TestTerminalContext.ClearCurrent();

      // Act & Assert
      Should.Throw<InvalidOperationException>(() => _ = TestTerminalContext.Terminal);

      await Task.CompletedTask;
    }

    public static async Task Should_not_touch_global_instance_when_clearing_without_snapshot()
    {
      // Arrange - set the process-global Instance directly (bypassing SetCurrent)
      ITerminal terminal = TimeWarp.Terminal.Terminal.Instance;
      using TestTerminal testTerminal = new();
      TimeWarp.Terminal.Terminal.Instance = testTerminal;

      try
      {
        // Act - ClearCurrent only manages the async-local context
        TestTerminalContext.ClearCurrent();

        // Assert - the directly-assigned global is not TestTerminalContext's to clean
        TimeWarp.Terminal.Terminal.Instance.ShouldBe(testTerminal);
      }
      finally
      {
        TimeWarp.Terminal.Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_isolate_parallel_contexts()
    {
      // Arrange - two async flows, each with its own context; the global is never mutated
      ITerminal terminal = TimeWarp.Terminal.Terminal.Instance;
      using TestTerminal terminalATestTerminal = new();
      using TestTerminal terminalBTestTerminal = new();

      // Act
      Task taskA = Task.Run(async () =>
      {
        using IDisposable disposable = TestTerminalContext.Use(terminalATestTerminal);
        await Task.Delay(10);
        TimeWarp.Terminal.Terminal.WriteLine("from A");
        await Task.Delay(10);
        TimeWarp.Terminal.Terminal.WriteLine("A again");
      });
      Task taskB = Task.Run(async () =>
      {
        using IDisposable disposable = TestTerminalContext.Use(terminalBTestTerminal);
        await Task.Delay(10);
        TimeWarp.Terminal.Terminal.WriteLine("from B");
        await Task.Delay(10);
        TimeWarp.Terminal.Terminal.WriteLine("B again");
      });
      await Task.WhenAll(taskA, taskB);

      // Assert - each context saw only its own writes and the global never changed
      terminalATestTerminal.Output.ShouldContain("from A");
      terminalATestTerminal.Output.ShouldContain("A again");
      terminalATestTerminal.Output.ShouldNotContain("from B");
      terminalBTestTerminal.Output.ShouldContain("from B");
      terminalBTestTerminal.Output.ShouldContain("B again");
      terminalBTestTerminal.Output.ShouldNotContain("from A");
      TimeWarp.Terminal.Terminal.Instance.ShouldBe(terminal);
    }

    public static async Task Should_restore_format_provider_on_clear()
    {
      // Arrange
      IFormatProvider? formatProvider = TimeWarp.Terminal.Terminal.FormatProvider;
      using TestTerminal testTerminal = new();

      try
      {
        // Act - a test that sets FormatProvider inside a context gets it restored on clear
        TestTerminalContext.SetCurrent(testTerminal);
        TimeWarp.Terminal.Terminal.FormatProvider = System.Globalization.CultureInfo.InvariantCulture;
        TestTerminalContext.ClearCurrent();

        // Assert
        TimeWarp.Terminal.Terminal.FormatProvider.ShouldBe(formatProvider);
      }
      finally
      {
        TimeWarp.Terminal.Terminal.FormatProvider = formatProvider;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_restore_on_use_scope_dispose()
    {
      // Arrange
      ITerminal terminal = TimeWarp.Terminal.Terminal.Instance;
      using TestTerminal testTerminal = new();

      // Act
      using (IDisposable disposable = TestTerminalContext.Use(testTerminal))
      {
        TimeWarp.Terminal.Terminal.Instance.ShouldBe(testTerminal);
        TimeWarp.Terminal.Terminal.WriteLine("Scoped output");
      }

      // Assert
      testTerminal.OutputContains("Scoped output").ShouldBeTrue();
      TimeWarp.Terminal.Terminal.Instance.ShouldBe(terminal);

      await Task.CompletedTask;
    }

    public static async Task Should_isolate_format_provider_across_parallel_use_scopes()
    {
      IFormatProvider? formatProvider = TimeWarp.Terminal.Terminal.FormatProvider;
      using TestTerminal terminalATestTerminal = new();
      using TestTerminal terminalBTestTerminal = new();
      System.Globalization.NumberFormatInfo commaProviderNumberFormatInfo = new() { NumberDecimalSeparator = "," };
      System.Globalization.NumberFormatInfo periodProviderNumberFormatInfo = new() { NumberDecimalSeparator = "." };
      TaskCompletionSource taskCompletionSource = new();
      int readyCount = 0;

      try
      {
        Task taskA = Task.Run(async () =>
        {
          using IDisposable disposable = TestTerminalContext.Use(terminalATestTerminal);
          TimeWarp.Terminal.Terminal.FormatProvider = commaProviderNumberFormatInfo;
          if (Interlocked.Increment(ref readyCount) == 2)
          {
            taskCompletionSource.SetResult();
          }

          await taskCompletionSource.Task;
          TimeWarp.Terminal.Terminal.Write("{0:0.0}", 1.5);
          TimeWarp.Terminal.Terminal.FormatProvider.ShouldBe(commaProviderNumberFormatInfo);
        });
        Task taskB = Task.Run(async () =>
        {
          using IDisposable disposable = TestTerminalContext.Use(terminalBTestTerminal);
          TimeWarp.Terminal.Terminal.FormatProvider = periodProviderNumberFormatInfo;
          if (Interlocked.Increment(ref readyCount) == 2)
          {
            taskCompletionSource.SetResult();
          }

          await taskCompletionSource.Task;
          TimeWarp.Terminal.Terminal.Write("{0:0.0}", 1.5);
          TimeWarp.Terminal.Terminal.FormatProvider.ShouldBe(periodProviderNumberFormatInfo);
        });
        await Task.WhenAll(taskA, taskB);

        terminalATestTerminal.Output.ShouldBe("1,5");
        terminalBTestTerminal.Output.ShouldBe("1.5");
        TimeWarp.Terminal.Terminal.FormatProvider.ShouldBe(formatProvider);
      }
      finally
      {
        TimeWarp.Terminal.Terminal.FormatProvider = formatProvider;
      }
    }

    public static async Task Should_not_share_snapshot_stack_across_forked_use_scopes()
    {
      ITerminal terminal = TimeWarp.Terminal.Terminal.Instance;
      using TestTerminal outerTestTerminal = new();
      using TestTerminal innerTestTerminal = new();
      TaskCompletionSource innerEnteredTaskCompletionSource = new();
      TaskCompletionSource parentDisposedTaskCompletionSource = new();

      Task innerTask;
      using (IDisposable disposable = TestTerminalContext.Use(outerTestTerminal))
      {
        innerTask = Task.Run(async () =>
        {
          using IDisposable disposable = TestTerminalContext.Use(innerTestTerminal);
          innerEnteredTaskCompletionSource.SetResult();
          await parentDisposedTaskCompletionSource.Task;
          TimeWarp.Terminal.Terminal.Instance.ShouldBe(innerTestTerminal);
          TimeWarp.Terminal.Terminal.WriteLine("inner");
        });

        await innerEnteredTaskCompletionSource.Task;
        TimeWarp.Terminal.Terminal.WriteLine("outer");
      }

      TimeWarp.Terminal.Terminal.Instance.ShouldBe(terminal);
      parentDisposedTaskCompletionSource.SetResult();
      await innerTask;

      outerTestTerminal.Output.ShouldContain("outer");
      outerTestTerminal.Output.ShouldNotContain("inner");
      innerTestTerminal.Output.ShouldContain("inner");
      innerTestTerminal.Output.ShouldNotContain("outer");
    }
  }

}
#endregion
