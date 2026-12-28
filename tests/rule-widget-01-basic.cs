#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test Rule widget basic functionality
#endregion

#region Design
// When the title consumes the available width, colored rules must avoid negative line lengths.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.RuleWidget
{
  [TestTag("Widgets")]
  public class RuleWidgetBasicTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<RuleWidgetBasicTests>();

    public static async Task Should_render_simple_rule_at_specified_width()
    {
      Rule rule = new RuleBuilder().Build();

      string rendered = rule.Render(40);

      rendered.Length.ShouldBe(40);
      rendered.ShouldBe(new string('─', 40));

      await Task.CompletedTask;
    }

    public static async Task Should_flatten_title_before_centering_or_falling_back_to_title_only()
    {
      Rule rule = new RuleBuilder().Title("A\r\nB\rC\nD\u2028E").Build();

      rule.Render(13).ShouldBe("─ A B C D E ─");
      rule.Render(12).ShouldBe("A B C D E");

      await Task.CompletedTask;
    }

    public static async Task Should_render_rule_with_centered_title()
    {
      Rule rule = new RuleBuilder().Title("Test").Build();

      string rendered = rule.Render(40);

      rendered.ShouldContain("Test");
      rendered.ShouldContain("─");

      int testIndex = rendered.IndexOf("Test", StringComparison.Ordinal);
      testIndex.ShouldBeGreaterThan(10);
      testIndex.ShouldBeLessThan(25);

      await Task.CompletedTask;
    }

    public static async Task Should_render_rule_with_doubled_style()
    {
      Rule rule = new RuleBuilder().Style(LineStyle.Doubled).Build();

      string rendered = rule.Render(20);

      rendered.ShouldBe(new string('═', 20));

      await Task.CompletedTask;
    }

    public static async Task Should_render_rule_with_heavy_style()
    {
      Rule rule = new RuleBuilder().Style(LineStyle.Heavy).Build();

      string rendered = rule.Render(20);

      rendered.ShouldBe(new string('━', 20));

      await Task.CompletedTask;
    }

    public static async Task Should_render_rule_with_color()
    {
      Rule rule = new RuleBuilder().Color(AnsiColors.Cyan).Build();

      string rendered = rule.Render(20);

      rendered.ShouldContain(AnsiColors.Cyan);
      rendered.ShouldContain(AnsiColors.Reset);

      await Task.CompletedTask;
    }

    public static async Task Should_render_rule_with_fixed_width()
    {
      Rule rule = new RuleBuilder().Width(30).Build();

      string rendered = rule.Render(80);

      rendered.Length.ShouldBe(30);

      await Task.CompletedTask;
    }

    public static async Task Should_handle_title_longer_than_width()
    {
      Rule rule = new RuleBuilder().Title("This is a very long title").Build();

      string rendered = rule.Render(20);

      rendered.ShouldContain("This is a very long title");

      await Task.CompletedTask;
    }

    public static async Task Should_handle_colored_title_longer_than_width()
    {
      Rule rule = new RuleBuilder()
        .Title("This is a very long title")
        .Color(AnsiColors.Yellow)
        .Build();

      string rendered = rule.Render(20);

      rendered.ShouldContain("This is a very long title");

      await Task.CompletedTask;
    }

    public static async Task Should_preserve_title_ansi_codes_when_colored()
    {
      string styledTitle = "Test".Cyan();
      Rule rule = new RuleBuilder().Title(styledTitle).Color(AnsiColors.Yellow).Build();

      string rendered = rule.Render(40);

      rendered.ShouldContain(AnsiColors.Cyan);

      rendered.ShouldContain(AnsiColors.Yellow);

      await Task.CompletedTask;
    }

    public static async Task Should_build_independent_snapshots()
    {
      RuleBuilder ruleBuilder = new RuleBuilder()
        .Title("First")
        .Width(20);

      Rule firstRule = ruleBuilder.Build();
      ReferenceEquals(firstRule, ruleBuilder.Build()).ShouldBeTrue();

      _ = ruleBuilder
        .Title("Second")
        .Width(40);

      Rule secondRule = ruleBuilder.Build();

      ReferenceEquals(firstRule, secondRule).ShouldBeFalse();
      firstRule.Title.ShouldBe("First");
      firstRule.Width.ShouldBe(20);
      secondRule.Title.ShouldBe("Second");
      secondRule.Width.ShouldBe(40);

      await Task.CompletedTask;
    }
  }
}
