#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test Table natural width when output is redirected, and window fitting on a terminal.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TableWidgetNaturalWidth
{

  [TestTag("Widgets")]
  public class TableWidgetNaturalWidthTests
  {
    // Content 40+30+20+1+22 = 113. A bordered row of 5 columns adds 3*5+1 = 16. Total 129.
    // The Grow column is one cell, below the grow floor, so a flex pass would be wider.
    private const int NaturalWidth = 129;

    private static readonly string ShrinkCell = new('A', 40);

    private static readonly string HoldCell = new('B', 30);

    private static readonly string DropCell = new('C', 20);

    private static readonly string WideCell = new('E', 22);

    [ModuleInitializer]
    internal static void Register() => RegisterTests<TableWidgetNaturalWidthTests>();

    public static async Task Should_render_natural_width_without_shrink_drop_or_grow()
    {
      // Arrange — Shrink, no-shrink, DropPriority, Grow, and Expand are all set.
      Table table = WideTable();

      // Act
      string[] lines = table.RenderNatural();

      // Assert
      AssertLines(lines, NaturalWidth, "RenderNatural");
      string rendered = string.Join('\n', lines);
      rendered.ShouldNotContain("…");
      rendered.ShouldContain(ShrinkCell);
      rendered.ShouldContain(HoldCell);
      rendered.ShouldContain(DropCell);
      rendered.ShouldContain(WideCell);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_explicit_render_width()
    {
      // Arrange
      Table table = WideTable();

      // Act
      string[] fitted = table.Render(80);
      string[] natural = table.RenderNatural();

      // Assert — Render(int) still fits the width it is given.
      fitted.Length.ShouldBeGreaterThan(0);
      AnsiStringUtils.GetVisibleLength(fitted[0]).ShouldBeLessThanOrEqualTo(80);
      AnsiStringUtils.GetVisibleLength(fitted[0]).ShouldBeLessThan(NaturalWidth);
      AnsiStringUtils.GetVisibleLength(natural[0]).ShouldBe(NaturalWidth);

      await Task.CompletedTask;
    }

    public static async Task Should_cap_natural_width_at_max_width()
    {
      // Arrange — content is wider than MaxWidth, so the cap still truncates.
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("Name") { MaxWidth = 4 })
        .AddRow("ABCDEFGH")
        .Build();

      // Act
      string[] lines = table.RenderNatural();

      // Assert — one column of 4 plus border overhead of 4.
      AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBe(8);
      string plain = AnsiStringUtils.StripAnsiCodes(lines[3]);
      plain.ShouldContain("…");
      plain.ShouldNotContain("ABCDEFGH");

      await Task.CompletedTask;
    }

    public static async Task Should_ignore_min_width_grow_and_expand_at_natural_width()
    {
      // Arrange — the same flags fill a terminal and add nothing when there is no window.
      Table table = new TableBuilder()
        .AddColumn(new TableColumn("N") { MinWidth = 20, Grow = true })
        .AddRow("N")
        .Expand()
        .Build();

      // Act
      string[] fitted = table.Render(80);
      string[] natural = table.RenderNatural();

      // Assert — content width 1 plus border overhead of 4.
      AnsiStringUtils.GetVisibleLength(fitted[0]).ShouldBe(80);
      AnsiStringUtils.GetVisibleLength(natural[0]).ShouldBe(5);

      await Task.CompletedTask;
    }

    public static async Task Should_choose_width_from_each_write_table_overload()
    {
      (string Name, Action<ITerminal> Write)[] writes =
      [
        ("builder", terminal => terminal.WriteTable(ConfigureWide)),
        ("table", terminal => terminal.WriteTable(WideTable())),
        ("builder-color", terminal => terminal.WriteTable(ConfigureWide, ConsoleColor.Cyan)),
        ("table-color", terminal => terminal.WriteTable(WideTable(), ConsoleColor.Green, ConsoleColor.Black))
      ];

      foreach ((string name, Action<ITerminal> write) in writes)
      {
        AssertRedirected(write, 80, name);
        AssertRedirected(write, 200, name);
        AssertFitted(write, 80, name);
        AssertFitted(write, 120, name);
        AssertFitted(write, 200, name);
      }

      await Task.CompletedTask;
    }

    public static async Task Should_choose_width_from_each_terminal_facade_overload()
    {
      (string Name, Action Write)[] writes =
      [
        ("static-builder", () => Terminal.WriteTable(ConfigureWide)),
        ("static-table", () => Terminal.WriteTable(WideTable())),
        ("static-builder-color", () => Terminal.WriteTable(ConfigureWide, ConsoleColor.Cyan)),
        ("static-table-color", () => Terminal.WriteTable(WideTable(), ConsoleColor.Green))
      ];

      ITerminal terminal = Terminal.Instance;
      try
      {
        foreach ((string name, Action write) in writes)
        {
          AssertStaticRedirected(write, 80, name);
          AssertStaticRedirected(write, 200, name);
          AssertStaticFitted(write, 80, name);
          AssertStaticFitted(write, 120, name);
          AssertStaticFitted(write, 200, name);
        }
      }
      finally
      {
        Terminal.Instance = terminal;
      }

      await Task.CompletedTask;
    }

    private static void ConfigureWide(TableBuilder tableBuilder)
    {
      _ = tableBuilder
        .AddColumn(new TableColumn("Fit"))
        .AddColumn(new TableColumn("Hold") { Shrink = false })
        .AddColumn(new TableColumn("Drop") { DropPriority = 1 })
        .AddColumn(new TableColumn("G") { Grow = true })
        .AddColumn(new TableColumn("Wide"))
        .AddRow(ShrinkCell, HoldCell, DropCell, "G", WideCell)
        .Expand();
    }

    private static Table WideTable()
    {
      TableBuilder tableBuilder = new();
      ConfigureWide(tableBuilder);
      return tableBuilder.Build();
    }

    private static void AssertRedirected(Action<ITerminal> write, int windowWidth, string name)
    {
      using TestTerminal testTerminal = new()
      {
        IsOutputRedirected = true,
        WindowWidth = windowWidth
      };

      write(testTerminal);
      AssertOutput(testTerminal.Output, NaturalWidth, exact: true, $"{name} redirected {windowWidth}");
      AssertFullContent(testTerminal.Output, name);
    }

    private static void AssertFitted(Action<ITerminal> write, int windowWidth, string name)
    {
      using TestTerminal testTerminal = new()
      {
        IsOutputRedirected = false,
        WindowWidth = windowWidth
      };

      write(testTerminal);
      AssertOutput(testTerminal.Output, windowWidth, exact: false, $"{name} window {windowWidth}");
    }

    private static void AssertStaticRedirected(Action write, int windowWidth, string name)
    {
      using TestTerminal testTerminal = new()
      {
        IsOutputRedirected = true,
        WindowWidth = windowWidth
      };

      Terminal.Instance = testTerminal;
      write();
      AssertOutput(testTerminal.Output, NaturalWidth, exact: true, $"{name} redirected {windowWidth}");
      AssertFullContent(testTerminal.Output, name);
    }

    private static void AssertStaticFitted(Action write, int windowWidth, string name)
    {
      using TestTerminal testTerminal = new()
      {
        IsOutputRedirected = false,
        WindowWidth = windowWidth
      };

      Terminal.Instance = testTerminal;
      write();
      AssertOutput(testTerminal.Output, windowWidth, exact: false, $"{name} window {windowWidth}");
    }

    private static void AssertLines(string[] lines, int width, string label)
    {
      lines.Length.ShouldBeGreaterThan(0, label);
      foreach (string line in lines)
      {
        AnsiStringUtils.GetVisibleLength(line).ShouldBe(width, label);
      }
    }

    private static void AssertOutput(string output, int width, bool exact, string label)
    {
      int counted = 0;
      string[] parts = output.Split('\n');
      foreach (string part in parts)
      {
        string line = part.TrimEnd('\r');
        if (line.Length == 0)
        {
          continue;
        }

        int visible = AnsiStringUtils.GetVisibleLength(line);
        if (exact)
        {
          visible.ShouldBe(width, label);
        }
        else
        {
          visible.ShouldBeLessThanOrEqualTo(width, label);
        }

        counted++;
      }

      counted.ShouldBeGreaterThan(0, label);
    }

    private static void AssertFullContent(string output, string name)
    {
      output.ShouldNotContain("…", Case.Sensitive, name);
      output.ShouldContain(ShrinkCell, Case.Sensitive, name);
      output.ShouldContain(HoldCell, Case.Sensitive, name);
      output.ShouldContain(DropCell, Case.Sensitive, name);
      output.ShouldContain(WideCell, Case.Sensitive, name);
    }
  }

} // namespace TimeWarp.Terminal.Tests.Core.TableWidgetNaturalWidth
#endregion
