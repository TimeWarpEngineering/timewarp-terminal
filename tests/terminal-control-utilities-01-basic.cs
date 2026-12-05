#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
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
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.Beep();

      // Assert
      testTerminal.BeepCount.ShouldBe(1);

      await Task.CompletedTask;
    }

    public static async Task Should_beep_multiple_times_increment_count()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.Beep();
      testTerminal.Beep();
      testTerminal.Beep();

      // Assert
      testTerminal.BeepCount.ShouldBe(3);

      await Task.CompletedTask;
    }

    public static async Task Should_beep_with_parameters_capture_frequency_and_duration()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.Beep(800, 200);

      // Assert
      testTerminal.LastBeepFrequency.ShouldBe(800);
      testTerminal.LastBeepDuration.ShouldBe(200);
      testTerminal.BeepCount.ShouldBe(1);

      await Task.CompletedTask;
    }

    public static async Task Should_beep_with_parameters_overwrite_previous()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.Beep(500, 100);
      testTerminal.Beep(1000, 300);

      // Assert
      testTerminal.LastBeepFrequency.ShouldBe(1000);
      testTerminal.LastBeepDuration.ShouldBe(300);
      testTerminal.BeepCount.ShouldBe(2);

      await Task.CompletedTask;
    }

    public static async Task Should_treat_control_c_as_input_default_false()
    {
      // Arrange & Act
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.TreatControlCAsInput.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_treat_control_c_as_input_get_and_set()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.TreatControlCAsInput = true;

      // Assert
      testTerminal.TreatControlCAsInput.ShouldBeTrue();

      // Act
      testTerminal.TreatControlCAsInput = false;

      // Assert
      testTerminal.TreatControlCAsInput.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_title_default_empty_string()
    {
      // Arrange & Act
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.Title.ShouldBe(string.Empty);

      await Task.CompletedTask;
    }

    public static async Task Should_title_get_and_set()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Act
      testTerminal.Title = "My App";

      // Assert
      testTerminal.Title.ShouldBe("My App");

      // Act
      testTerminal.Title = "Different Title";

      // Assert
      testTerminal.Title.ShouldBe("Different Title");

      await Task.CompletedTask;
    }

    public static async Task Should_key_available_false_when_no_keys_queued()
    {
      // Arrange
      using TestTerminal testTerminal = new();

      // Assert
      testTerminal.KeyAvailable.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_key_available_true_when_keys_queued()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.A);

      // Assert
      testTerminal.KeyAvailable.ShouldBeTrue();

      await Task.CompletedTask;
    }

    public static async Task Should_key_available_false_after_keys_dequeued()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.QueueKey(ConsoleKey.A);

      // Act
      testTerminal.ReadKey();

      // Assert
      testTerminal.KeyAvailable.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_key_available_true_with_multiple_keys()
    {
      // Arrange
      using TestTerminal testTerminal = new();
      testTerminal.QueueKeys("abc");

      // Assert
      testTerminal.KeyAvailable.ShouldBeTrue();

      // Act - read one key
      testTerminal.ReadKey();

      // Assert - still true
      testTerminal.KeyAvailable.ShouldBeTrue();

      // Act - read remaining keys
      testTerminal.ReadKey();
      testTerminal.ReadKey();

      // Assert - now false
      testTerminal.KeyAvailable.ShouldBeFalse();

      await Task.CompletedTask;
    }

    public static async Task Should_key_available_true_with_constructor_input()
    {
      // Arrange - no queued keys, but unread constructor input remains
      using TestTerminal testTerminal = new("x");

      // Assert - ReadKey would synthesize keys from the constructor input
      testTerminal.KeyAvailable.ShouldBeTrue();

      // Act - consume 'x' (ReadKey also queues the synthesized Enter)
      testTerminal.ReadKey();

      // Assert - Enter still queued
      testTerminal.KeyAvailable.ShouldBeTrue();

      // Act - consume Enter
      testTerminal.ReadKey();

      // Assert - queue empty and constructor input exhausted
      testTerminal.KeyAvailable.ShouldBeFalse();

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.TerminalControlUtilities
#endregion
