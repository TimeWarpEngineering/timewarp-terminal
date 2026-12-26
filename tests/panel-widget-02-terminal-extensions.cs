#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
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
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      // Act
      testTerminal.WritePanel("Hello World");

      // Assert
      testTerminal.Output.ShouldContain("Hello World");
      testTerminal.Output.ShouldContain("╭"); // rounded corners by default
      testTerminal.Output.ShouldContain("╯");

      await Task.CompletedTask;
    }

    public static async Task Should_write_panel_with_header()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      // Act
      testTerminal.WritePanel("Content here", "Notice");

      // Assert
      testTerminal.Output.ShouldContain("Notice");
      testTerminal.Output.ShouldContain("Content here");

      await Task.CompletedTask;
    }

    public static async Task Should_write_panel_with_border_style()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      // Act
      testTerminal.WritePanel("Test", BorderStyle.Doubled);

      // Assert
      testTerminal.Output.ShouldContain("╔"); // double border
      testTerminal.Output.ShouldContain("║");
      testTerminal.Output.ShouldContain("╝");

      await Task.CompletedTask;
    }

    public static async Task Should_write_panel_with_fluent_builder()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      // Act
      testTerminal.WritePanel(panelBuilder => panelBuilder
          .Header("Configuration")
          .Content("Setting: value")
          .Border(BorderStyle.Rounded)
          .Padding(2, 1));

      // Assert
      testTerminal.Output.ShouldContain("Configuration");
      testTerminal.Output.ShouldContain("Setting: value");
      testTerminal.Output.ShouldContain("╭");

      await Task.CompletedTask;
    }

    public static async Task Should_write_preconfigured_panel()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Panel panel = new PanelBuilder()
        .Header("Test")
        .Content("Content")
        .Border(BorderStyle.Heavy)
        .BorderColor(AnsiColors.Yellow)
        .Build();

      // Act
      testTerminal.WritePanel(panel);

      // Assert
      testTerminal.Output.ShouldContain("Test");
      testTerminal.Output.ShouldContain("Content");
      testTerminal.Output.ShouldContain("┏"); // heavy border
      testTerminal.Output.ShouldContain(AnsiColors.Yellow);

      await Task.CompletedTask;
    }

    public static async Task Should_use_terminal_width()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 60 };

      // Act
      testTerminal.WritePanel("Test content");

      // Assert
      string[] lines = testTerminal.Output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
      TimeWarp.Terminal.AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBe(60);

      await Task.CompletedTask;
    }

    public static async Task Should_handle_multiline_content()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      // Act
      testTerminal.WritePanel("Line 1\nLine 2\nLine 3");

      // Assert
      testTerminal.Output.ShouldContain("Line 1");
      testTerminal.Output.ShouldContain("Line 2");
      testTerminal.Output.ShouldContain("Line 3");

      await Task.CompletedTask;
    }

    public static async Task Should_write_panel_with_styled_header()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      // Act
      testTerminal.WritePanel(panelBuilder => panelBuilder
          .Header("Results".Cyan().Bold())
          .Content("Success"));

      // Assert
      testTerminal.Output.ShouldContain("Results");
      testTerminal.Output.ShouldContain(AnsiColors.Cyan);
      testTerminal.Output.ShouldContain("Success");

      await Task.CompletedTask;
    }

    public static async Task Should_include_newlines_between_panel_lines()
    {
      // Arrange
      using TestTerminal testTerminal = new() { WindowWidth = 40 };

      // Act
      testTerminal.WritePanel("Content");

      // Assert
      // Should have 3 lines: top, content, bottom
      string[] lines = testTerminal.Output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
      lines.Length.ShouldBe(3);

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.PanelWidgetTerminal
#endregion
