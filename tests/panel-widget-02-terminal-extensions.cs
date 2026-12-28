#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test Panel widget terminal extension methods
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.PanelWidgetTerminal
{
  [TestTag("Widgets")]
  public class PanelTerminalExtensionTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<PanelTerminalExtensionTests>();

    public static async Task Should_restore_panel_colors_after_a_short_reset()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WritePanel("\e[1mhead\e[m tail", BorderStyle.Rounded, ConsoleColor.Red, ConsoleColor.Black);

      testTerminal.Output.ShouldContain("head\e[m" + AnsiColors.BrightRed + AnsiColors.BgBlack + " tail");

      await Task.CompletedTask;
    }

    public static async Task Should_write_simple_panel_to_terminal()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WritePanel("Hello World");

      testTerminal.Output.ShouldContain("Hello World");
      testTerminal.Output.ShouldContain("╭");
      testTerminal.Output.ShouldContain("╯");

      await Task.CompletedTask;
    }

    public static async Task Should_write_panel_with_header()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WritePanel("Content here", "Notice");

      testTerminal.Output.ShouldContain("Notice");
      testTerminal.Output.ShouldContain("Content here");

      await Task.CompletedTask;
    }

    public static async Task Should_write_panel_with_border_style()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WritePanel("Test", BorderStyle.Doubled);

      testTerminal.Output.ShouldContain("╔");
      testTerminal.Output.ShouldContain("║");
      testTerminal.Output.ShouldContain("╝");

      await Task.CompletedTask;
    }

    public static async Task Should_write_panel_with_fluent_builder()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WritePanel(panelBuilder => panelBuilder
          .Header("Configuration")
          .Content("Setting: value")
          .Border(BorderStyle.Rounded)
          .Padding(2, 1));

      testTerminal.Output.ShouldContain("Configuration");
      testTerminal.Output.ShouldContain("Setting: value");
      testTerminal.Output.ShouldContain("╭");

      await Task.CompletedTask;
    }

    public static async Task Should_write_preconfigured_panel()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Panel panel = new PanelBuilder()
        .Header("Test")
        .Content("Content")
        .Border(BorderStyle.Heavy)
        .BorderColor(AnsiColors.Yellow)
        .Build();

      testTerminal.WritePanel(panel);

      testTerminal.Output.ShouldContain("Test");
      testTerminal.Output.ShouldContain("Content");
      testTerminal.Output.ShouldContain("┏");
      testTerminal.Output.ShouldContain(AnsiColors.Yellow);

      await Task.CompletedTask;
    }

    public static async Task Should_use_terminal_width()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 60 };

      testTerminal.WritePanel("Test content");

      string[] lines = testTerminal.Output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBe(60);

      await Task.CompletedTask;
    }

    public static async Task Should_handle_multiline_content()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WritePanel("Line 1\nLine 2\nLine 3");

      testTerminal.Output.ShouldContain("Line 1");
      testTerminal.Output.ShouldContain("Line 2");
      testTerminal.Output.ShouldContain("Line 3");

      await Task.CompletedTask;
    }

    public static async Task Should_write_panel_with_styled_header()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WritePanel(panelBuilder => panelBuilder
          .Header("Results".Cyan().Bold())
          .Content("Success"));

      testTerminal.Output.ShouldContain("Results");
      testTerminal.Output.ShouldContain(AnsiColors.Cyan);
      testTerminal.Output.ShouldContain("Success");

      await Task.CompletedTask;
    }

    public static async Task Should_include_newlines_between_panel_lines()
    {
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      testTerminal.WritePanel("Content");

      string[] lines = testTerminal.Output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
      lines.Length.ShouldBe(3);

      await Task.CompletedTask;
    }
  }
}
