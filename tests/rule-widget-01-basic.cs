#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test Rule widget basic functionality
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
      // Arrange
      Rule rule = new RuleBuilder().Build();

      // Act
      string rendered = rule.Render(40);

      // Assert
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
      // Arrange
      Rule rule = new RuleBuilder().Title("Test").Build();

      // Act
      string rendered = rule.Render(40);

      // Assert
      rendered.ShouldContain("Test");
      rendered.ShouldContain("─");

      // Title should be roughly centered
      int testIndex = rendered.IndexOf("Test", StringComparison.Ordinal);
      testIndex.ShouldBeGreaterThan(10);
      testIndex.ShouldBeLessThan(25);

      await Task.CompletedTask;
    }

    public static async Task Should_render_rule_with_doubled_style()
    {
      // Arrange
      Rule rule = new RuleBuilder().Style(LineStyle.Doubled).Build();

      // Act
      string rendered = rule.Render(20);

      // Assert
      rendered.ShouldBe(new string('═', 20));

      await Task.CompletedTask;
    }

    public static async Task Should_render_rule_with_heavy_style()
    {
      // Arrange
      Rule rule = new RuleBuilder().Style(LineStyle.Heavy).Build();

      // Act
      string rendered = rule.Render(20);

      // Assert
      rendered.ShouldBe(new string('━', 20));

      await Task.CompletedTask;
    }

    public static async Task Should_render_rule_with_color()
    {
      // Arrange
      Rule rule = new RuleBuilder().Color(AnsiColors.Cyan).Build();

      // Act
      string rendered = rule.Render(20);

      // Assert
      rendered.ShouldContain(AnsiColors.Cyan);
      rendered.ShouldContain(AnsiColors.Reset);

      await Task.CompletedTask;
    }

    public static async Task Should_render_rule_with_fixed_width()
    {
      // Arrange
      Rule rule = new RuleBuilder().Width(30).Build();

      // Act
      string rendered = rule.Render(80); // Terminal width should be ignored

      // Assert
      rendered.Length.ShouldBe(30);

      await Task.CompletedTask;
    }

    public static async Task Should_handle_title_longer_than_width()
    {
      // Arrange
      Rule rule = new RuleBuilder().Title("This is a very long title").Build();

      // Act
      string rendered = rule.Render(20);

      // Assert - Should just show the title if not enough space
      rendered.ShouldContain("This is a very long title");

      await Task.CompletedTask;
    }

    // Regression: the colored path used to recompute negative line lengths and throw
    // ArgumentOutOfRangeException instead of falling back to showing just the title
    public static async Task Should_handle_colored_title_longer_than_width()
    {
      // Arrange
      Rule rule = new RuleBuilder()
        .Title("This is a very long title")
        .Color(AnsiColors.Yellow)
        .Build();

      // Act
      string rendered = rule.Render(20);

      // Assert - Should just show the title if not enough space
      rendered.ShouldContain("This is a very long title");

      await Task.CompletedTask;
    }

    public static async Task Should_preserve_title_ansi_codes_when_colored()
    {
      // Arrange
      string styledTitle = "Test".Cyan();
      Rule rule = new RuleBuilder().Title(styledTitle).Color(AnsiColors.Yellow).Build();

      // Act
      string rendered = rule.Render(40);

      // Assert - Title should keep its color
      rendered.ShouldContain(AnsiColors.Cyan);
      // Line color should be applied
      rendered.ShouldContain(AnsiColors.Yellow);

      await Task.CompletedTask;
    }

    public static async Task Should_build_independent_snapshots()
    {
      // Regression: Build() returned the live rule instance, so building twice
      // returned the same object and post-Build builder calls mutated it.
      // Arrange
      RuleBuilder ruleBuilder = new RuleBuilder()
        .Title("First")
        .Width(20);

      // Act
      Rule firstRule = ruleBuilder.Build();

      _ = ruleBuilder
        .Title("Second")
        .Width(40);

      Rule secondRule = ruleBuilder.Build();

      // Assert
      ReferenceEquals(firstRule, secondRule).ShouldBeFalse();
      firstRule.Title.ShouldBe("First");
      firstRule.Width.ShouldBe(20);
      secondRule.Title.ShouldBe("Second");
      secondRule.Width.ShouldBe(40);

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.RuleWidget
#endregion
