#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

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
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WriteRule();

      testTerminal.Output.ShouldContain(new string('─', 40));

      await Task.CompletedTask;
    }

    public static async Task Should_write_rule_with_title()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WriteRule("Section");

      testTerminal.Output.ShouldContain("Section");
      testTerminal.Output.ShouldContain("─");

      await Task.CompletedTask;
    }

    public static async Task Should_write_rule_with_styled_title()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WriteRule("Results".Cyan().Bold());

      testTerminal.Output.ShouldContain("Results");
      testTerminal.Output.ShouldContain(AnsiColors.Cyan);

      await Task.CompletedTask;
    }

    public static async Task Should_write_rule_with_style()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WriteRule(LineStyle.Doubled);

      testTerminal.Output.ShouldContain(new string('═', 40));

      await Task.CompletedTask;
    }

    public static async Task Should_write_rule_with_fluent_builder()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WriteRule(ruleBuilder => ruleBuilder
          .Title("Configuration")
          .Style(LineStyle.Doubled)
          .Color(AnsiColors.Cyan));

      testTerminal.Output.ShouldContain("Configuration");
      testTerminal.Output.ShouldContain("═");
      testTerminal.Output.ShouldContain(AnsiColors.Cyan);

      await Task.CompletedTask;
    }

    public static async Task Should_write_preconfigured_rule()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Rule rule = new RuleBuilder()
        .Title("Test")
        .Style(LineStyle.Heavy)
        .Color(AnsiColors.Yellow)
        .Build();

      testTerminal.WriteRule(rule);

      testTerminal.Output.ShouldContain("Test");
      testTerminal.Output.ShouldContain("━");
      testTerminal.Output.ShouldContain(AnsiColors.Yellow);

      await Task.CompletedTask;
    }

    public static async Task Should_use_terminal_width()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 60 };

      testTerminal.WriteRule();

      string output = testTerminal.Output.TrimEnd();
      output.ShouldBe(new string('─', 60));

      await Task.CompletedTask;
    }

    public static async Task Should_handle_narrow_terminal()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 20 };

      testTerminal.WriteRule("Short");

      testTerminal.Output.ShouldContain("Short");
      testTerminal.Output.ShouldContain("─");

      await Task.CompletedTask;
    }

    public static async Task Should_include_newline_after_rule()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WriteRule();

      testTerminal.Output.ShouldEndWith(Environment.NewLine);

      await Task.CompletedTask;
    }
  }
}
