#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test Terminal static facade widget methods
#endregion
// CA1849: We deliberately test sync methods in async test methods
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

    // ========== Table Tests ==========

    public static async Task Should_write_table_with_builder()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Terminal.WriteTable(tableBuilder => tableBuilder
            .AddColumn("Name")
            .AddColumn("Value")
            .AddRow("Foo", "123"));

        // Assert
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
      // Arrange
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

        // Act
        Terminal.WriteTable(table);

        // Assert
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

    // ========== Panel Tests ==========

    public static async Task Should_write_panel_with_builder()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Terminal.WritePanel(panelBuilder => panelBuilder
            .Header("Configuration")
            .Content("Setting: value"));

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Terminal.WritePanel("Hello World", header: "Greeting");

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Terminal.WritePanel("Simple content", header: null);

        // Assert
        testTerminal.Output.ShouldContain("Simple content");
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    // Regression: the positional forms were once ambiguous (CS0121) between the
    // (string, string?) and (string, string?, ConsoleColor?, ConsoleColor?) overloads,
    // which only consumer code exercised. Compiling these calls IS the test.
    public static async Task Should_write_panel_with_positional_arguments()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Terminal.WritePanel("Positional content");
        Terminal.WritePanel("More content", "Positional Header");

        // Assert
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

    // ========== Rule Tests ==========

    public static async Task Should_write_rule_with_title()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Terminal.WriteRule("Section Title");

        // Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Terminal.WriteRule();

        // Assert
        testTerminal.Output.ShouldContain("─");
        // Output should be approximately WindowWidth (40) + newline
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Terminal.WriteRule(ruleBuilder => ruleBuilder
            .Title("Configuration")
            .Style(LineStyle.Doubled)
            .Color(AnsiColors.Cyan));

        // Assert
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

    // ========== Link Tests ==========

    public static async Task Should_write_hyperlink()
    {
      // Arrange - WriteLink only emits OSC 8 when the terminal supports hyperlinks
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40, SupportsHyperlinks = true };
      Terminal.Instance = testTerminal;

      try
      {
        // Act
        Terminal.WriteLink("https://github.com", "GitHub");

        // Assert - Should contain OSC 8 escape sequences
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

    // ========== Null Argument Tests ==========

    public static async Task Should_throw_write_table_with_null_configure()
    {
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act & Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act & Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act & Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act & Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act & Assert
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
      // Arrange
      ITerminal terminal = Terminal.Instance;
      using TestTerminal testTerminal = new() { WindowWidth = 40 };
      Terminal.Instance = testTerminal;

      try
      {
        // Act & Assert
        Should.Throw<ArgumentNullException>(() => Terminal.WriteLink("https://example.com", null!));
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.TerminalStaticWidget
#endregion
