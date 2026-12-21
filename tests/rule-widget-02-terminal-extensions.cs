#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test Rule widget terminal extension methods
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.RuleWidgetTerminal
{

  [TestTag("Widgets")]
  public class RuleTerminalExtensionTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<RuleTerminalExtensionTests>();

    public static async Task Should_write_simple_rule_to_terminal()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      // Act
      testTerminal.WriteRule();

      // Assert
      testTerminal.Output.ShouldContain(new string('─', 40));

      await Task.CompletedTask;
    }

    public static async Task Should_write_rule_with_title()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      // Act
      testTerminal.WriteRule("Section");

      // Assert
      testTerminal.Output.ShouldContain("Section");
      testTerminal.Output.ShouldContain("─");

      await Task.CompletedTask;
    }

    public static async Task Should_write_rule_with_styled_title()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      // Act
      testTerminal.WriteRule("Results".Cyan().Bold());

      // Assert
      testTerminal.Output.ShouldContain("Results");
      testTerminal.Output.ShouldContain(AnsiColors.Cyan);

      await Task.CompletedTask;
    }

    public static async Task Should_write_rule_with_style()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      // Act
      testTerminal.WriteRule(LineStyle.Doubled);

      // Assert
      testTerminal.Output.ShouldContain(new string('═', 40));

      await Task.CompletedTask;
    }

    public static async Task Should_write_rule_with_fluent_builder()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      // Act
      testTerminal.WriteRule(ruleBuilder => ruleBuilder
          .Title("Configuration")
          .Style(LineStyle.Doubled)
          .Color(AnsiColors.Cyan));

      // Assert
      testTerminal.Output.ShouldContain("Configuration");
      testTerminal.Output.ShouldContain("═");
      testTerminal.Output.ShouldContain(AnsiColors.Cyan);

      await Task.CompletedTask;
    }

    public static async Task Should_write_preconfigured_rule()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Rule rule = new RuleBuilder()
        .Title("Test")
        .Style(LineStyle.Heavy)
        .Color(AnsiColors.Yellow)
        .Build();

      // Act
      testTerminal.WriteRule(rule);

      // Assert
      testTerminal.Output.ShouldContain("Test");
      testTerminal.Output.ShouldContain("━");
      testTerminal.Output.ShouldContain(AnsiColors.Yellow);

      await Task.CompletedTask;
    }

    public static async Task Should_use_terminal_width()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 60 };

      // Act
      testTerminal.WriteRule();

      // Assert
      string output = testTerminal.Output.TrimEnd();
      output.ShouldBe(new string('─', 60));

      await Task.CompletedTask;
    }

    public static async Task Should_handle_narrow_terminal()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 20 };

      // Act
      testTerminal.WriteRule("Short");

      // Assert
      testTerminal.Output.ShouldContain("Short");
      testTerminal.Output.ShouldContain("─");

      await Task.CompletedTask;
    }

    public static async Task Should_include_newline_after_rule()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      // Act
      testTerminal.WriteRule();

      // Assert
      testTerminal.Output.ShouldEndWith(Environment.NewLine);

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.RuleWidgetTerminal
#endregion
