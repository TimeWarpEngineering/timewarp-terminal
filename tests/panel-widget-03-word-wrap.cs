#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test Panel widget word wrapping functionality
#endregion

#region Design
// A 20-cell row leaves 16 content cells. Styles must close before the right border.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.PanelWidgetWrap
{
  [TestTag("Widgets")]
  public class PanelWidgetWordWrapTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<PanelWidgetWordWrapTests>();

    public static async Task Should_wrap_long_content_within_panel_width()
    {
      string longText = "Learn how to get started with building web products with ASP.NET Core. This course covers the fundamentals of ASP.NET Core web development.";
      Panel panel = new PanelBuilder().Content(longText).Width(80).Build();

      string[] lines = panel.Render(80);

      foreach (string line in lines)
      {
        int visibleLength = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(line);
        visibleLength.ShouldBeLessThanOrEqualTo(80);
      }

      lines.Length.ShouldBeGreaterThan(3);

      await Task.CompletedTask;
    }

    public static async Task Should_wrap_content_preserving_ansi_codes()
    {
      string styledText = $"{AnsiColors.Red}This is a very long red text that should wrap properly{AnsiColors.Reset} and continue with normal text that also needs wrapping.";
      Panel panel = new PanelBuilder().Content(styledText).Width(40).Build();

      string[] lines = panel.Render(40);

      foreach (string line in lines)
      {
        int visibleLength = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(line);
        visibleLength.ShouldBeLessThanOrEqualTo(40);
      }

      string allContent = string.Concat(lines);
      allContent.ShouldContain(AnsiColors.Red);

      await Task.CompletedTask;
    }

    public static async Task Should_not_wrap_when_WordWrap_is_false()
    {
      string longText = "This is a very long line that would normally wrap but WordWrap is disabled.";
      Panel panel = new PanelBuilder().Content(longText).Width(40).WordWrap(false).Build();

      string[] lines = panel.Render(40);

      lines.Length.ShouldBe(3);

      lines[1].ShouldContain("This is a very long line");

      await Task.CompletedTask;
    }

    public static async Task Should_truncate_overlong_lines_when_WordWrap_is_false()
    {
      string plainLong = "This plain line is far longer than the panel content area allows.";
      string coloredLong = $"{AnsiColors.Red}This red line is also far longer than the content area allows.{AnsiColors.Reset}";
      Panel panel = new PanelBuilder()
        .Content($"{plainLong}\n{coloredLong}")
        .Width(30)
        .WordWrap(false)
        .Build();

      string[] lines = panel.Render(30);

      lines.Length.ShouldBe(4);

      foreach (string line in lines)
      {
        TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(line).ShouldBe(30);
      }

      lines[1].ShouldEndWith("│");
      lines[2].ShouldEndWith("│");

      lines[2].ShouldContain(AnsiColors.Red);
      lines[2].ShouldContain(AnsiColors.Reset + " │");

      await Task.CompletedTask;
    }

    public static async Task Should_wrap_content_with_hyperlinks()
    {
      string hyperlink = "\x1b]8;;https://example.com\x1b\\Click here for more details and information about this topic\x1b]8;;\x1b\\";
      Panel panel = new PanelBuilder().Content(hyperlink).Width(50).Build();

      string[] lines = panel.Render(50);

      foreach (string line in lines)
      {
        int visibleLength = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(line);
        visibleLength.ShouldBeLessThanOrEqualTo(50);
      }

      await Task.CompletedTask;
    }

    public static async Task Should_wrap_very_long_word()
    {
      string longWord = "Supercalifragilisticexpialidocious";
      Panel panel = new PanelBuilder().Content(longWord).Width(20).Build();

      string[] lines = panel.Render(20);

      foreach (string line in lines)
      {
        int visibleLength = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(line);
        visibleLength.ShouldBeLessThanOrEqualTo(20);
      }

      lines.Length.ShouldBeGreaterThan(3);

      await Task.CompletedTask;
    }

    public static async Task Should_preserve_explicit_newlines_while_wrapping()
    {
      string multilineText = "First paragraph with some long text that needs wrapping.\nSecond paragraph that also contains long text for wrapping.";
      Panel panel = new PanelBuilder().Content(multilineText).Width(40).Build();

      string[] lines = panel.Render(40);

      foreach (string line in lines)
      {
        int visibleLength = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(line);
        visibleLength.ShouldBeLessThanOrEqualTo(40);
      }

      lines.Length.ShouldBeGreaterThan(4);

      await Task.CompletedTask;
    }

    public static async Task Should_handle_empty_content_with_wrapping()
    {
      Panel panel = new PanelBuilder().Content("").Width(40).WordWrap(true).Build();

      string[] lines = panel.Render(40);

      lines.Length.ShouldBe(3);

      await Task.CompletedTask;
    }

    public static async Task Should_use_WordWrap_from_builder()
    {
      string longText = "This is a long line that would wrap if WordWrap was enabled.";
      Panel panel = new PanelBuilder()
        .Content(longText)
        .Width(30)
        .WordWrap(false)
        .Build();

      string[] lines = panel.Render(30);

      lines.Length.ShouldBe(3);

      await Task.CompletedTask;
    }

    public static async Task Should_wrap_with_proper_visible_width()
    {
      string text = "Hello World! This is a test.";
      Panel panel = new PanelBuilder().Content(text).Width(20).PaddingHorizontal(1).Build();

      string[] lines = panel.Render(20);

      lines.Length.ShouldBeGreaterThan(3);

      foreach (string line in lines)
      {
        int visibleLength = TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(line);
        visibleLength.ShouldBe(20);
      }

      await Task.CompletedTask;
    }
  }
}
