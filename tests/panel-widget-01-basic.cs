#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test Panel widget basic functionality
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.PanelWidget
{
  [TestTag("Widgets")]
  public class PanelWidgetBasicTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<PanelWidgetBasicTests>();

    public static async Task Should_align_borders_around_tabbed_content()
    {
      string[] lines = new PanelBuilder().Content("a\tb").Build().Render(20);

      lines[1].ShouldContain("a    b");
      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[1])
        .ShouldBe(TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[0]));

      await Task.CompletedTask;
    }

    public static async Task Should_render_simple_panel_with_content()
    {
      Panel panel = new PanelBuilder().Content("Hello World").Build();

      string[] lines = panel.Render(40);

      lines.Length.ShouldBe(3);
      lines[0].ShouldContain("╭");
      lines[0].ShouldContain("╮");
      lines[1].ShouldContain("Hello World");
      lines[1].ShouldContain("│");
      lines[2].ShouldContain("╰");
      lines[2].ShouldContain("╯");

      await Task.CompletedTask;
    }

    public static async Task Should_render_panel_with_header()
    {
      Panel panel = new PanelBuilder().Header("Notice").Content("Important info").Build();

      string[] lines = panel.Render(40);

      lines[0].ShouldContain("Notice");
      lines[1].ShouldContain("Important info");

      await Task.CompletedTask;
    }

    public static async Task Should_render_panel_with_square_border()
    {
      Panel panel = new PanelBuilder().Content("Test").Border(BorderStyle.Square).Build();

      string[] lines = panel.Render(20);

      lines[0].ShouldContain("┌");
      lines[0].ShouldContain("┐");
      lines[2].ShouldContain("└");
      lines[2].ShouldContain("┘");

      await Task.CompletedTask;
    }

    public static async Task Should_render_panel_with_double_border()
    {
      Panel panel = new PanelBuilder().Content("Test").Border(BorderStyle.Doubled).Build();

      string[] lines = panel.Render(20);

      lines[0].ShouldContain("╔");
      lines[0].ShouldContain("╗");
      lines[0].ShouldContain("═");
      lines[1].ShouldContain("║");
      lines[2].ShouldContain("╚");
      lines[2].ShouldContain("╝");

      await Task.CompletedTask;
    }

    public static async Task Should_render_panel_with_heavy_border()
    {
      Panel panel = new PanelBuilder().Content("Test").Border(BorderStyle.Heavy).Build();

      string[] lines = panel.Render(20);

      lines[0].ShouldContain("┏");
      lines[0].ShouldContain("┓");
      lines[0].ShouldContain("━");
      lines[1].ShouldContain("┃");
      lines[2].ShouldContain("┗");
      lines[2].ShouldContain("┛");

      await Task.CompletedTask;
    }

    public static async Task Should_render_multiline_content()
    {
      Panel panel = new PanelBuilder().Content("Line 1\nLine 2\nLine 3").Build();

      string[] lines = panel.Render(40);

      lines.Length.ShouldBe(5);
      lines[1].ShouldContain("Line 1");
      lines[2].ShouldContain("Line 2");
      lines[3].ShouldContain("Line 3");

      await Task.CompletedTask;
    }

    public static async Task Should_render_panel_with_vertical_padding()
    {
      Panel panel = new PanelBuilder().Content("Content").PaddingVertical(1).Build();

      string[] lines = panel.Render(40);

      lines.Length.ShouldBe(5);
      lines[1].ShouldNotContain("Content");
      lines[2].ShouldContain("Content");
      lines[3].ShouldNotContain("Content");

      await Task.CompletedTask;
    }

    public static async Task Should_render_panel_with_horizontal_padding()
    {
      Panel panel = new PanelBuilder().Content("Hi").PaddingHorizontal(3).Build();

      string[] lines = panel.Render(40);

      lines[1].ShouldContain("│   Hi");

      await Task.CompletedTask;
    }

    public static async Task Should_render_panel_with_fixed_width()
    {
      Panel panel = new PanelBuilder().Content("Test").Width(20).Build();

      string[] lines = panel.Render(80);

      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBe(20);
      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[2]).ShouldBe(20);

      await Task.CompletedTask;
    }

    public static async Task Should_render_panel_with_border_color()
    {
      Panel panel = new PanelBuilder().Content("Test").BorderColor(AnsiColors.Cyan).Build();

      string[] lines = panel.Render(30);

      lines[0].ShouldContain(AnsiColors.Cyan);
      lines[0].ShouldContain(AnsiColors.Reset);
      lines[1].ShouldContain(AnsiColors.Cyan);
      lines[2].ShouldContain(AnsiColors.Cyan);

      await Task.CompletedTask;
    }

    public static async Task Should_render_panel_without_border_when_style_is_none()
    {
      Panel panel = new PanelBuilder().Content("Line 1\nLine 2").Border(BorderStyle.None).Build();

      string[] lines = panel.Render(40);

      lines.Length.ShouldBe(2);
      lines[0].ShouldBe(" Line 1".PadRight(40));
      lines[1].ShouldBe(" Line 2".PadRight(40));

      await Task.CompletedTask;
    }

    public static async Task Should_wrap_borderless_content_below_a_single_padded_header()
    {
      Panel panel = new PanelBuilder()
        .Border(BorderStyle.None)
        .BorderColor(AnsiColors.Cyan)
        .Width(8)
        .Padding(2, 1)
        .Header("A\r\nBcd")
        .Content("one two")
        .Build();

      string[] lines = panel.Render(40);

      lines.Length.ShouldBe(5);
      lines[0].ShouldBe("  A Bc  ");
      lines[1].ShouldBe("        ");
      lines[2].ShouldBe("  one   ");
      lines[3].ShouldBe("  two   ");
      lines[4].ShouldBe("        ");

      await Task.CompletedTask;
    }

    public static async Task Should_truncate_borderless_content_and_keep_one_content_column()
    {
      Panel panel = new PanelBuilder().Border(BorderStyle.None).WordWrap(false).Content("abcdef").Build();

      panel.Render(5).Single().ShouldBe(" abc ");
      panel.Render(0).Single().ShouldBe(" a ");
      panel = panel with { Content = null };
      panel.Render(5).Single().ShouldBe("     ");

      await Task.CompletedTask;
    }

    public static async Task Should_measure_and_render_a_single_line_header()
    {
      Panel panel = new PanelBuilder().Header("A\r\nB\rC\nD").Build();

      panel.Render(13)[0].ShouldBe("╭─ A B C D ─╮");
      panel.Render(12)[0].ShouldBe("╭──────────╮");

      await Task.CompletedTask;
    }

    public static async Task Should_handle_empty_content()
    {
      Panel panel = new PanelBuilder().Content("").Build();

      string[] lines = panel.Render(20);

      lines.Length.ShouldBe(3);

      await Task.CompletedTask;
    }

    public static async Task Should_handle_null_content()
    {
      Panel panel = new PanelBuilder().Content(null).Build();

      string[] lines = panel.Render(20);

      lines.Length.ShouldBe(3);

      await Task.CompletedTask;
    }

    public static async Task Should_widen_panel_so_default_padding_keeps_uniform_line_width()
    {
      Panel panel = new PanelBuilder().Content("X").Width(4).Build();

      string[] lines = panel.Render(80);

      int expectedWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      expectedWidth.ShouldBeGreaterThanOrEqualTo(5);
      foreach (string line in lines)
      {
        AnsiStringUtils.GetVisibleLength(line).ShouldBe(expectedWidth);
      }

      lines[1].ShouldEndWith("│");

      await Task.CompletedTask;
    }

    public static async Task Should_widen_panel_for_larger_horizontal_padding()
    {
      Panel panel = new PanelBuilder().Content("X").Width(4).PaddingHorizontal(2).Build();

      string[] lines = panel.Render(80);

      int expectedWidth = AnsiStringUtils.GetVisibleLength(lines[0]);
      expectedWidth.ShouldBeGreaterThanOrEqualTo(7);
      foreach (string line in lines)
      {
        AnsiStringUtils.GetVisibleLength(line).ShouldBe(expectedWidth);
      }

      lines[1].ShouldEndWith("│");

      await Task.CompletedTask;
    }

    public static async Task Should_normalize_crlf_content_with_border()
    {
      Panel panel = new PanelBuilder().Content("Line1\r\nLine2").Build();

      string[] lines = panel.Render(40);

      lines.Length.ShouldBe(4);
      lines[1].ShouldContain("Line1");
      lines[2].ShouldContain("Line2");
      foreach (string line in lines)
      {
        line.ShouldNotContain("\r");
      }

      lines[1].ShouldStartWith("│");
      lines[2].ShouldStartWith("│");

      await Task.CompletedTask;
    }

    public static async Task Should_normalize_crlf_content_without_border()
    {
      Panel panel = new PanelBuilder()
        .Content("Line1\r\nLine2")
        .Border(BorderStyle.None)
        .Build();

      string[] lines = panel.Render(40);

      lines.Length.ShouldBe(2);
      lines[0].ShouldBe(" Line1".PadRight(40));
      lines[1].ShouldBe(" Line2".PadRight(40));

      await Task.CompletedTask;
    }

    public static async Task Should_build_independent_snapshots()
    {
      PanelBuilder panelBuilder = new PanelBuilder()
        .Header("First")
        .Content("A")
        .Width(20);

      Panel firstPanel = panelBuilder.Build();
      ReferenceEquals(firstPanel, panelBuilder.Build()).ShouldBeTrue();

      _ = panelBuilder
        .Header("Second")
        .Content("B")
        .Width(30);

      Panel secondPanel = panelBuilder.Build();

      ReferenceEquals(firstPanel, secondPanel).ShouldBeFalse();
      firstPanel.Header.ShouldBe("First");
      firstPanel.Content.ShouldBe("A");
      firstPanel.Width.ShouldBe(20);
      secondPanel.Header.ShouldBe("Second");
      secondPanel.Content.ShouldBe("B");
      secondPanel.Width.ShouldBe(30);

      await Task.CompletedTask;
    }

    public static async Task Should_clamp_negative_padding_without_throwing()
    {
      Panel panel = new PanelBuilder()
        .Content("Hi")
        .Padding(-3, -2)
        .Width(20)
        .Build();
      panel = panel with { PaddingHorizontal = -5, PaddingVertical = -4 };

      string[] lines = panel.Render(80);

      foreach (string line in lines)
      {
        AnsiStringUtils.GetVisibleLength(line).ShouldBe(20);
      }

      await Task.CompletedTask;
    }
  }
}
