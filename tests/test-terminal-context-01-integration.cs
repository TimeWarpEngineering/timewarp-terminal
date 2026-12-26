#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Terminal.Use routing, async isolation, and production dependencies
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

    public static async Task Should_scope_any_terminal_and_restore_nested_formatting()
    {
      ITerminal terminal = Terminal.Instance;
      IFormatProvider? formatProvider = Terminal.FormatProvider;
      using TestTerminal testTerminal = new();

      using (Terminal.Use(testTerminal))
      {
        Terminal.FormatProvider = System.Globalization.CultureInfo.InvariantCulture;
        using (Terminal.Use(TimeWarpTerminal.Default))
        {
          Terminal.FormatProvider.ShouldBe(System.Globalization.CultureInfo.InvariantCulture);
          Terminal.FormatProvider = null;
          await Task.Yield();
          Terminal.Instance.ShouldBe(TimeWarpTerminal.Default);
          Terminal.FormatProvider.ShouldBeNull();
        }

        Terminal.Instance.ShouldBe(testTerminal);
        Terminal.FormatProvider.ShouldBe(System.Globalization.CultureInfo.InvariantCulture);
      }

      Terminal.Instance.ShouldBe(terminal);
      Terminal.FormatProvider.ShouldBe(formatProvider);
    }

    public static async Task Should_reject_null_without_changing_the_active_scope()
    {
      using TestTerminal testTerminal = new();
      using IDisposable disposable = Terminal.Use(testTerminal);
      Should.Throw<ArgumentNullException>(() => Terminal.Use(null!));
      Terminal.Instance.ShouldBe(testTerminal);
      await Task.CompletedTask;
    }

    public static async Task Should_restore_only_when_the_scope_is_disposed()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();
      using (Terminal.Use(testTerminal))
      {
        testTerminal.Dispose();
        Terminal.Instance.ShouldBe(testTerminal);
      }

      Terminal.Instance.ShouldBe(terminal);
      await Task.CompletedTask;
    }

    public static async Task Should_keep_test_type_names_out_of_production_sources()
    {
      string source = Path.Combine(Path.GetDirectoryName(SourcePath())!, "..", "source");
      foreach (string file in Directory.EnumerateFiles(source, "*.cs", SearchOption.AllDirectories))
      {
        if (Path.GetFileName(file).StartsWith("test-", StringComparison.Ordinal)
          || Path.GetRelativePath(source, file).Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj"))
        {
          continue;
        }

        string code = await File.ReadAllTextAsync(file);
        code.ShouldNotMatch(@"\bTest[A-Z]\w*", file);
      }

      static string SourcePath([CallerFilePath] string path = "") => path;
    }

    public static async Task Should_isolate_parallel_contexts()
    {
      // Arrange - two async flows, each with its own context; the global is never mutated
      ITerminal terminal = Terminal.Instance;
      using TestTerminal terminalATestTerminal = new();
      using TestTerminal terminalBTestTerminal = new();

      // Act
      Task taskA = Task.Run(async () =>
      {
        using IDisposable disposable = Terminal.Use(terminalATestTerminal);
        await Task.Delay(10);
        Terminal.WriteLine("from A");
        await Task.Delay(10);
        Terminal.WriteLine("A again");
      });
      Task taskB = Task.Run(async () =>
      {
        using IDisposable disposable = Terminal.Use(terminalBTestTerminal);
        await Task.Delay(10);
        Terminal.WriteLine("from B");
        await Task.Delay(10);
        Terminal.WriteLine("B again");
      });
      await Task.WhenAll(taskA, taskB);

      // Assert - each context saw only its own writes and the global never changed
      terminalATestTerminal.Output.ShouldContain("from A");
      terminalATestTerminal.Output.ShouldContain("A again");
      terminalATestTerminal.Output.ShouldNotContain("from B");
      terminalBTestTerminal.Output.ShouldContain("from B");
      terminalBTestTerminal.Output.ShouldContain("B again");
      terminalBTestTerminal.Output.ShouldNotContain("from A");
      Terminal.Instance.ShouldBe(terminal);
    }

    public static async Task Should_restore_on_use_scope_dispose()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new();

      // Act
      using (IDisposable disposable = TestTerminalContext.Use(testTerminal))
      {
        Terminal.Instance.ShouldBe(testTerminal);
        Terminal.WriteLine("Scoped output");
      }

      // Assert
      testTerminal.OutputContains("Scoped output").ShouldBeTrue();
      Terminal.Instance.ShouldBe(terminal);

      await Task.CompletedTask;
    }

    public static async Task Should_isolate_format_provider_across_parallel_use_scopes()
    {
      IFormatProvider? formatProvider = Terminal.FormatProvider;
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
          using IDisposable disposable = Terminal.Use(terminalATestTerminal);
          Terminal.FormatProvider = commaProviderNumberFormatInfo;
          if (Interlocked.Increment(ref readyCount) == 2)
          {
            taskCompletionSource.SetResult();
          }

          await taskCompletionSource.Task;
          Terminal.Write("{0:0.0}", 1.5);
          Terminal.FormatProvider.ShouldBe(commaProviderNumberFormatInfo);
        });
        Task taskB = Task.Run(async () =>
        {
          using IDisposable disposable = Terminal.Use(terminalBTestTerminal);
          Terminal.FormatProvider = periodProviderNumberFormatInfo;
          if (Interlocked.Increment(ref readyCount) == 2)
          {
            taskCompletionSource.SetResult();
          }

          await taskCompletionSource.Task;
          Terminal.Write("{0:0.0}", 1.5);
          Terminal.FormatProvider.ShouldBe(periodProviderNumberFormatInfo);
        });
        await Task.WhenAll(taskA, taskB);

        terminalATestTerminal.Output.ShouldBe("1,5");
        terminalBTestTerminal.Output.ShouldBe("1.5");
        Terminal.FormatProvider.ShouldBe(formatProvider);
      }
      finally
      {
        Terminal.FormatProvider = formatProvider;
      }
    }

    public static async Task Should_not_share_snapshot_stack_across_forked_use_scopes()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal outerTestTerminal = new();
      using TestTerminal innerTestTerminal = new();
      TaskCompletionSource innerEnteredTaskCompletionSource = new();
      TaskCompletionSource parentDisposedTaskCompletionSource = new();

      Task innerTask;
      using (IDisposable disposable = Terminal.Use(outerTestTerminal))
      {
        innerTask = Task.Run(async () =>
        {
          using IDisposable disposable = Terminal.Use(innerTestTerminal);
          innerEnteredTaskCompletionSource.SetResult();
          await parentDisposedTaskCompletionSource.Task;
          Terminal.Instance.ShouldBe(innerTestTerminal);
          Terminal.WriteLine("inner");
        });

        await innerEnteredTaskCompletionSource.Task;
        Terminal.WriteLine("outer");
      }

      Terminal.Instance.ShouldBe(terminal);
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
