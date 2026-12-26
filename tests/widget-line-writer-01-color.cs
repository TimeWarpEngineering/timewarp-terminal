#!/usr/bin/env -S dotnet --
#:property AssemblyName=TimeWarp.Terminal.Tests
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Verify that widget writes honor output capabilities while Render preserves styles.
#endregion

#region Design
// Evaluate redirection and NO_COLOR independently without changing the process environment.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.WidgetLineWriterColor
{
  [TestTag("Widgets")]
  public class WidgetLineWriterColorTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<WidgetLineWriterColorTests>();

    public static Task Should_write_plain_widgets_when_redirected() =>
      CheckWidgets(new(false, true, _ => null), expectColor: false);

    public static Task Should_write_plain_widgets_for_no_color() =>
      CheckWidgets(new(false, false, name => name == "NO_COLOR" ? "1" : null), expectColor: false);

    public static Task Should_keep_widget_colors_on_color_terminals() =>
      CheckWidgets(new(false, false, _ => null), expectColor: true);

    private static Task CheckWidgets(TerminalCapabilities terminalCapabilities, bool expectColor)
    {
      using TestTerminal testTerminal = new()
      {
        WindowWidth = 40,
        IsOutputRedirected = terminalCapabilities.IsOutputRedirected,
        SupportsColor = terminalCapabilities.SupportsColor
      };
      Table table = new TableBuilder()
        .AddColumn("Status".Green())
        .AddRow("Ready".Cyan())
        .BorderColor(AnsiColors.Yellow)
        .Build();
      Panel panel = new PanelBuilder().Content("Panel").BorderColor(AnsiColors.Red).Build();
      Rule rule = new RuleBuilder().Title("Rule").Color(AnsiColors.Blue).Build();

      string[] rows = testTerminal.IsOutputRedirected ? table.RenderNatural() : table.Render(testTerminal.WindowWidth);
      string rendered = string.Join(Environment.NewLine,
        [.. rows, .. panel.Render(testTerminal.WindowWidth), rule.Render(testTerminal.WindowWidth), ""]);
      rendered.ShouldContain("Ready".Cyan());
      rendered.ShouldContain("Status".Green());
      rendered.ShouldContain(AnsiColors.Yellow);
      rendered.ShouldContain(AnsiColors.Red);
      rendered.ShouldContain(AnsiColors.Blue);

      _ = testTerminal.WriteTable(table).WritePanel(panel).WriteRule(rule);

      testTerminal.Output.ShouldBe(expectColor ? rendered : AnsiStringUtils.StripAnsiCodes(rendered));
      return Task.CompletedTask;
    }
  }
}
