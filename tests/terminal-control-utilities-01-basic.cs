#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test control/utility APIs on ITerminal (Beep, TreatControlCAsInput, Title, KeyAvailable)
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TerminalControlUtilities
{
  [TestTag("Terminal")]
  public class TerminalControlUtilityTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalControlUtilityTests>();

    public static async Task Should_beep_increment_count()
    {
      using TestTerminal testTerminal = new();

      testTerminal.Beep();

      testTerminal.BeepCount.ShouldBe(1);

      await Task.CompletedTask;
    }

    public static async Task Should_beep_multiple_times_increment_count()
    {
      using TestTerminal testTerminal = new();

      testTerminal.Beep();
      testTerminal.Beep();
      testTerminal.Beep();

      testTerminal.BeepCount.ShouldBe(3);

      await Task.CompletedTask;
    }

    public static async Task Should_beep_with_parameters_capture_frequency_and_duration()
    {
      using TestTerminal testTerminal = new();

      testTerminal.Beep(800, 200);

      testTerminal.LastBeepFrequency.ShouldBe(800);
      testTerminal.LastBeepDuration.ShouldBe(200);
      testTerminal.BeepCount.ShouldBe(1);

      await Task.CompletedTask;
    }

    public static async Task Should_beep_with_parameters_overwrite_previous()
    {
      using TestTerminal testTerminal = new();

      testTerminal.Beep(500, 100);
      testTerminal.Beep(1000, 300);

      testTerminal.LastBeepFrequency.ShouldBe(1000);
      testTerminal.LastBeepDuration.ShouldBe(300);
      testTerminal.BeepCount.ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_treat_control_c_as_input_default_false()
    {
      using TestTerminal testTerminal = new();

      testTerminal.TreatControlCAsInput.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_treat_control_c_as_input_get_and_set()
    {
      using TestTerminal testTerminal = new();

      testTerminal.TreatControlCAsInput = true;

      testTerminal.TreatControlCAsInput.ShouldBeTrue();

      testTerminal.TreatControlCAsInput = false;

      testTerminal.TreatControlCAsInput.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_title_default_empty_string()
    {
      using TestTerminal testTerminal = new();

      testTerminal.Title.ShouldBe(string.Empty);

      await Task.CompletedTask;
    }

    public static async Task Should_title_get_and_set()
    {
      using TestTerminal testTerminal = new();

      testTerminal.Title = "My App";

      testTerminal.Title.ShouldBe("My App");

      testTerminal.Title = "Different Title";

      testTerminal.Title.ShouldBe("Different Title");

      await Task.CompletedTask;
    }

    public static async Task Should_key_available_false_when_no_keys_queued()
    {
      using TestTerminal testTerminal = new();

      testTerminal.KeyAvailable.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_key_available_true_when_keys_queued()
    {
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.A);

      testTerminal.KeyAvailable.ShouldBeTrue();

      await Task.CompletedTask;
    }

    public static async Task Should_key_available_false_after_keys_dequeued()
    {
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.A);

      testTerminal.ReadKey();

      testTerminal.KeyAvailable.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_key_available_true_with_multiple_keys()
    {
      using TestTerminal testTerminal = new();
      testTerminal.QueueKeys("abc");

      testTerminal.KeyAvailable.ShouldBeTrue();

      testTerminal.ReadKey();

      testTerminal.KeyAvailable.ShouldBeTrue();

      testTerminal.ReadKey();
      testTerminal.ReadKey();

      testTerminal.KeyAvailable.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_key_available_true_with_constructor_input()
    {
      using TestTerminal testTerminal = new("x");

      testTerminal.KeyAvailable.ShouldBeTrue();

      testTerminal.ReadKey();

      testTerminal.KeyAvailable.ShouldBeTrue();

      testTerminal.ReadKey();

      testTerminal.KeyAvailable.ShouldBeFalse();

      await Task.CompletedTask;
    }
  }
}
