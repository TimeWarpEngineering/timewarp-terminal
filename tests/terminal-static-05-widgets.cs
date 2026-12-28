#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Purpose
// Test Terminal static facade widget methods
#endregion

#region Design
// Compiling the positional calls checks overload resolution between the
// two-argument overload and the overload with optional colors.
#endregion
#region Design
// CA1849: We deliberately test sync methods in async test methods
#endregion
#pragma warning disable CA1849

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TerminalStaticWidget
{
  [TestTag("Terminal")]
  public class TerminalStaticWidgetTests
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<TerminalStaticWidgetTests>();

    public static async Task Should_write_table_with_builder()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WriteTable(tableBuilder => tableBuilder
            .AddColumn("Name")
            .AddColumn("Value")
            .AddRow("Foo", "123"));

        testTerminal.Output.ShouldContain("┌");
        testTerminal.Output.ShouldContain("Foo");
        testTerminal.Output.ShouldContain("123");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_preconfigured_table()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Table table = new TableBuilder()
            .AddColumn("Name")
            .AddColumn("Value")
            .AddRow("Foo", "123")
            .Build();

        Terminal.WriteTable(table);

        testTerminal.Output.ShouldContain("┌");
        testTerminal.Output.ShouldContain("Foo");
        testTerminal.Output.ShouldContain("123");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_panel_with_builder()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WritePanel(panelBuilder => panelBuilder
            .Header("Configuration")
            .Content("Setting: value"));

        testTerminal.Output.ShouldContain("Configuration");
        testTerminal.Output.ShouldContain("Setting: value");
        testTerminal.Output.ShouldContain("╭");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_panel_with_content_and_header()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WritePanel("Hello World", header: "Greeting");

        testTerminal.Output.ShouldContain("Greeting");
        testTerminal.Output.ShouldContain("Hello World");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_panel_with_content_only()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WritePanel("Simple content", header: null);

        testTerminal.Output.ShouldContain("Simple content");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_panel_with_positional_arguments()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WritePanel("Positional content");
        Terminal.WritePanel("More content", "Positional Header");

        testTerminal.Output.ShouldContain("Positional content");
        testTerminal.Output.ShouldContain("Positional Header");
        testTerminal.Output.ShouldContain("More content");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_rule_with_title()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WriteRule("Section Title");

        testTerminal.Output.ShouldContain("Section Title");
        testTerminal.Output.ShouldContain("─");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_rule_without_title()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WriteRule();

        testTerminal.Output.ShouldContain("─");

        testTerminal.Output.Length.ShouldBeGreaterThanOrEqualTo(40);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_rule_with_builder()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WriteRule(ruleBuilder => ruleBuilder
            .Title("Configuration")
            .Style(LineStyle.Doubled)
            .Color(AnsiColors.Cyan));

        testTerminal.Output.ShouldContain("Configuration");
        testTerminal.Output.ShouldContain("═");
        testTerminal.Output.ShouldContain(AnsiColors.Cyan);
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_write_hyperlink()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40, SupportsHyperlinks = true };
      Terminal.Instance = testTerminal;

      try
      {
        Terminal.WriteLink("https://github.com", "GitHub");

        testTerminal.Output.ShouldContain("\x1b]8;;");
        testTerminal.Output.ShouldContain("https://github.com");
        testTerminal.Output.ShouldContain("GitHub");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_throw_write_table_with_null_configure()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Should.Throw<ArgumentNullException>(() => Terminal.WriteTable((Action<TableBuilder>)null!));
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_throw_write_table_with_null_table()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Should.Throw<ArgumentNullException>(() => Terminal.WriteTable((Table)null!));
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_throw_write_panel_with_null_configure()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Should.Throw<ArgumentNullException>(() => Terminal.WritePanel(null!));
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_throw_write_rule_with_null_configure()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Should.Throw<ArgumentNullException>(() => Terminal.WriteRule((Action<RuleBuilder>)null!));
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_throw_write_link_with_null_url()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Should.Throw<ArgumentNullException>(() => Terminal.WriteLink(null!, "text"));
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    public static async Task Should_throw_write_link_with_null_text()
    {
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        Should.Throw<ArgumentNullException>(() => Terminal.WriteLink("https://example.com", null!));
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }
  }
}
