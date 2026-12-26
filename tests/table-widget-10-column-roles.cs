#!/usr/bin/env -S dotnet --
#:project $(SourceDirectory)timewarp-terminal/timewarp-terminal.csproj

#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Test TableBuilder column role presets, ColumnDrop order, text wrap or truncation when narrow,
// and WriteTable at different window widths.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace TimeWarp.Terminal.Tests.Core.TableWidgetColumnRoles
{

  [TestTag("Widgets")]
  public class TableWidgetColumnRolesTests
  {
    private const string KeyCell = "KEY-0001";

    private static readonly string TitleCell = new('T', 60);

    private static readonly string FirstCell = new('F', 10);

    private static readonly string NextCell = new('N', 10);

    private static readonly string LaterCell = new('R', 10);

    private static readonly string LastCell = new('W', 10);

    [ModuleInitializer]
    internal static void Register() => RegisterTests<TableWidgetColumnRolesTests>();

    public static async Task Should_order_column_drop_values()
    {
      ((int)ColumnDrop.First).ShouldBe(400);
      ((int)ColumnDrop.Next).ShouldBe(300);
      ((int)ColumnDrop.Later).ShouldBe(200);
      ((int)ColumnDrop.Last).ShouldBe(100);
      ((int)ColumnDrop.None).ShouldBe(0);

      await Task.CompletedTask;
    }

    public static async Task Should_set_roles_with_defaults()
    {
      // Act
      Table table = new TableBuilder()
        .AddKeyColumn("Id")
        .AddTextColumn("Title")
        .AddContentColumn("Notes")
        .AddOptionalColumn("Path", ColumnDrop.Next)
        .Build();

      // Assert
      TableColumn keyTableColumn = table.Columns[0];
      keyTableColumn.Header.ShouldBe("Id");
      keyTableColumn.ColumnRole.ShouldBe(ColumnRole.Key);
      keyTableColumn.ColumnDrop.ShouldBe(ColumnDrop.None);

      TableColumn textTableColumn = table.Columns[1];
      textTableColumn.Header.ShouldBe("Title");
      textTableColumn.ColumnRole.ShouldBe(ColumnRole.Text);
      textTableColumn.ColumnDrop.ShouldBe(ColumnDrop.None);

      TableColumn contentTableColumn = table.Columns[2];
      contentTableColumn.Header.ShouldBe("Notes");
      contentTableColumn.ColumnRole.ShouldBe(ColumnRole.Content);
      contentTableColumn.ColumnDrop.ShouldBe(ColumnDrop.None);

      TableColumn optionalTableColumn = table.Columns[3];
      optionalTableColumn.Header.ShouldBe("Path");
      optionalTableColumn.ColumnRole.ShouldBe(ColumnRole.Content);
      optionalTableColumn.ColumnDrop.ShouldBe(ColumnDrop.Next);

      foreach (TableColumn columnTableColumn in table.Columns)
      {
        columnTableColumn.Alignment.ShouldBe(Alignment.Left, columnTableColumn.Header);
        columnTableColumn.MinWidth.ShouldBeNull(columnTableColumn.Header);
        columnTableColumn.MaxWidth.ShouldBeNull(columnTableColumn.Header);
        columnTableColumn.TruncateMode.ShouldBe(TruncateMode.End, columnTableColumn.Header);
      }

      await Task.CompletedTask;
    }

    public static async Task Should_forward_every_option()
    {
      // Act
      Table table = new TableBuilder()
        .AddKeyColumn("Id", Alignment.Right, 12, truncateMode: TruncateMode.Start)
        .AddTextColumn("Title", Alignment.Center, minWidth: 4, maxWidth: 13, truncateMode: TruncateMode.Middle)
        .AddContentColumn("Notes", Alignment.Right, minWidth: 5, maxWidth: 14, truncateMode: TruncateMode.Start)
        .AddOptionalColumn("Path", ColumnDrop.First, Alignment.Center, minWidth: 6, maxWidth: 15, truncateMode: TruncateMode.Middle)
        .Build();

      // Assert
      AssertOptions(table.Columns[0], Alignment.Right, null, 12, TruncateMode.Start);
      AssertOptions(table.Columns[1], Alignment.Center, 4, 13, TruncateMode.Middle);
      AssertOptions(table.Columns[2], Alignment.Right, 5, 14, TruncateMode.Start);
      AssertOptions(table.Columns[3], Alignment.Center, 6, 15, TruncateMode.Middle);
      table.Columns[0].ColumnRole.ShouldBe(ColumnRole.Key);
      table.Columns[1].ColumnRole.ShouldBe(ColumnRole.Text);
      table.Columns[2].ColumnRole.ShouldBe(ColumnRole.Content);
      table.Columns[3].ColumnDrop.ShouldBe(ColumnDrop.First);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_plain_columns_and_preserve_named_ranks()
    {
      TableColumn plainTableColumn = new TableBuilder().AddColumn("Name").Build().Columns[0];
      plainTableColumn.ColumnRole.ShouldBe(ColumnRole.Content);
      plainTableColumn.ColumnDrop.ShouldBe(ColumnDrop.None);
      foreach (ColumnDrop columnDrop in Enum.GetValues<ColumnDrop>())
      {
        Table table = new TableBuilder().AddOptionalColumn("Opt", columnDrop).Build();
        table.Columns[0].ColumnDrop.ShouldBe(columnDrop);
      }

      Should.Throw<ArgumentOutOfRangeException>(() => plainTableColumn.ColumnDrop = (ColumnDrop)1);
      Should.Throw<ArgumentOutOfRangeException>(() => plainTableColumn.ColumnRole = (ColumnRole)99);

      await Task.CompletedTask;
    }

    public static async Task Should_reject_null_or_empty_header()
    {
      TableBuilder tableBuilder = new();

      Should.Throw<ArgumentNullException>(() => tableBuilder.AddKeyColumn(null!));
      Should.Throw<ArgumentException>(() => tableBuilder.AddKeyColumn(""));
      Should.Throw<ArgumentNullException>(() => tableBuilder.AddTextColumn(null!));
      Should.Throw<ArgumentException>(() => tableBuilder.AddTextColumn(""));
      Should.Throw<ArgumentNullException>(() => tableBuilder.AddContentColumn(null!));
      Should.Throw<ArgumentException>(() => tableBuilder.AddContentColumn(""));
      Should.Throw<ArgumentNullException>(() => tableBuilder.AddOptionalColumn(null!, ColumnDrop.First));
      Should.Throw<ArgumentException>(() => tableBuilder.AddOptionalColumn("", ColumnDrop.First));
      tableBuilder.Build().Columns.Count.ShouldBe(0);

      await Task.CompletedTask;
    }

    public static async Task Should_drop_optional_columns_first_next_later_last()
    {
      // Arrange — natural widths: Id 8, Title 60, four optional columns of 10.
      // Bordered overhead is 3n+1, so six columns need 127, five 114, four 101, three 88, two 75.
      // The ranks are scrambled across positions so the order comes from the rank, not the position.
      Table table = DropTable();

      // Act + Assert — each width drops exactly one more rank.
      AssertVisible(table, 127, first: true, next: true, later: true, last: true);
      AssertVisible(table, 120, first: false, next: true, later: true, last: true);
      AssertVisible(table, 110, first: false, next: false, later: true, last: true);
      AssertVisible(table, 95, first: false, next: false, later: false, last: true);
      AssertVisible(table, 80, first: false, next: false, later: false, last: false);

      await Task.CompletedTask;
    }

    public static async Task Should_count_only_wrapping_text_with_an_explicit_minimum_at_its_floor()
    {
      // Two bordered columns need seven framing cells, ten for the title and ten for Last.
      Table table = new TableBuilder()
        .AddTextColumn("Title", minWidth: 10)
        .AddOptionalColumn("Last", ColumnDrop.Last)
        .AddRow(TitleCell, LastCell)
        .Build();

      string[] lines = table.Render(27);
      AnsiStringUtils.StripAnsiCodes(lines[3]).ShouldContain(LastCell);
      lines.Length.ShouldBe(10); // Three header lines, six title lines and the bottom border.
      foreach (string line in lines[3..^1])
      {
        AnsiStringUtils.StripAnsiCodes(line).ShouldContain(TitleCell[..10]);
        AnsiStringUtils.GetVisibleLength(line).ShouldBe(27);
      }

      table.Render(26)[3].ShouldNotContain(LastCell);
      table.RenderNatural()[3].ShouldContain(TitleCell);

      table.Columns[0].WordWrap = false;
      table.Render(27)[3].ShouldNotContain(LastCell);

      table.Columns[0].WordWrap = true;
      table.Columns[0].MinWidth = null;
      table.Render(27)[3].ShouldNotContain(LastCell);
      table.Render(77)[3].ShouldContain(LastCell);

      await Task.CompletedTask;
    }

    public static async Task Should_keep_key_whole_and_wrap_text_when_narrow()
    {
      // Arrange
      Table table = DropTable();

      foreach (int width in new[] { 60, 40, 30 })
      {
        // Act
        string[] lines = table.Render(width);

        // Assert — every optional column is gone, the key is whole, the title wraps onto more lines.
        string label = $"width {width}";
        string row = AnsiStringUtils.StripAnsiCodes(lines[3]);
        row.ShouldContain(KeyCell, Case.Sensitive, label);
        row.ShouldNotContain("…", Case.Sensitive, label);
        row.ShouldNotContain(TitleCell, Case.Sensitive, label);
        row.ShouldNotContain(FirstCell, Case.Sensitive, label);
        row.ShouldNotContain(LastCell, Case.Sensitive, label);
        lines.Length.ShouldBeGreaterThan(5, label);
        string title = string.Concat(lines.Skip(3).Select(line => AnsiStringUtils.StripAnsiCodes(line).Replace("│", "", StringComparison.Ordinal).Replace("─", "", StringComparison.Ordinal).Replace(KeyCell, "", StringComparison.Ordinal).Trim()));
        title.ShouldContain(TitleCell, Case.Sensitive, label);
        foreach (string line in lines)
        {
          AnsiStringUtils.GetVisibleLength(line).ShouldBeLessThanOrEqualTo(width, label);
        }
      }

      await Task.CompletedTask;
    }

    public static async Task Should_truncate_text_when_narrow_and_word_wrap_is_off()
    {
      // Arrange
      Table table = new TableBuilder()
        .AddKeyColumn("Id")
        .AddTextColumn("Title", wordWrap: false)
        .AddRow(KeyCell, TitleCell)
        .Build();

      foreach (int width in new[] { 60, 40, 30 })
      {
        // Act
        string[] lines = table.Render(width);

        // Assert — one line per row, the key is whole, the title is truncated.
        string label = $"width {width}";
        lines.Length.ShouldBe(5, label);
        string row = AnsiStringUtils.StripAnsiCodes(lines[3]);
        row.ShouldContain(KeyCell, Case.Sensitive, label);
        row.ShouldContain("…", Case.Sensitive, label);
        row.ShouldNotContain(TitleCell, Case.Sensitive, label);
        foreach (string line in lines)
        {
          AnsiStringUtils.GetVisibleLength(line).ShouldBeLessThanOrEqualTo(width, label);
        }
      }

      await Task.CompletedTask;
    }

    public static async Task Should_keep_text_and_content_columns_whole_when_table_fits()
    {
      // Arrange — natural widths: Id 8, Title 30, Notes 40, overhead 10. The row needs 88.
      string title = new('t', 30);
      string notes = new('n', 40);
      Table table = new TableBuilder()
        .AddKeyColumn("Id")
        .AddTextColumn("Title")
        .AddContentColumn("Notes")
        .AddRow(KeyCell, title, notes)
        .Build();

      foreach (int width in new[] { 88, 100, 120 })
      {
        // Act
        string[] lines = table.Render(width);

        // Assert — Title takes the spare width; Notes keeps its content width.
        string row = AnsiStringUtils.StripAnsiCodes(lines[3]);
        row.ShouldContain(KeyCell, Case.Sensitive, $"width {width}");
        row.ShouldContain(title, Case.Sensitive, $"width {width}");
        row.ShouldContain(notes, Case.Sensitive, $"width {width}");
        row.ShouldNotContain("…", Case.Sensitive, $"width {width}");
        AnsiStringUtils.GetVisibleLength(lines[0]).ShouldBe(width, $"width {width}");
        row.ShouldContain($"│ {notes} │", Case.Sensitive, $"width {width}");
      }

      // Redirected output renders at natural width, whatever the window is.
      using TestTerminal testTerminal = new()
      {
        IsOutputRedirected = true,
        WindowWidth = 40
      };

      _ = testTerminal.WriteTable(table);
      string output = testTerminal.Output;
      output.ShouldContain(KeyCell);
      output.ShouldContain(title);
      output.ShouldContain(notes);
      output.ShouldNotContain("…");
      AnsiStringUtils.GetVisibleLength(OutputLines(output)[0]).ShouldBe(88);

      await Task.CompletedTask;
    }

    public static async Task Should_render_at_the_reported_window_width()
    {
      Table table = DropTable();
      // Render(int) with an explicit width keeps its existing behavior.
      table.Render(0).Length.ShouldBe(0);

      (string Name, Action<ITerminal> Write)[] writes =
      [
        ("builder", terminal => terminal.WriteTable(ConfigureDrop)),
        ("table", terminal => terminal.WriteTable(DropTable())),
        ("builder-color", terminal => terminal.WriteTable(ConfigureDrop, ConsoleColor.Cyan)),
        ("table-color", terminal => terminal.WriteTable(DropTable(), ConsoleColor.Green, ConsoleColor.Black))
      ];

      foreach ((string name, Action<ITerminal> write) in writes)
      {
        foreach (int windowWidth in new[] { 40, 80, 120 })
        {
          using TestTerminal testTerminal = new()
          {
            IsOutputRedirected = false,
            WindowWidth = windowWidth
          };

          write(testTerminal);

          string label = $"{name} window {windowWidth}";
          string[] lines = [.. OutputLines(testTerminal.Output).Select(AnsiStringUtils.StripAnsiCodes)];
          string[] expected = [.. table.Render(windowWidth).Select(AnsiStringUtils.StripAnsiCodes)];
          lines.ShouldBe(expected, label);
          string.Join('\n', lines).ShouldContain(KeyCell, Case.Sensitive, label);
          foreach (string line in lines)
          {
            AnsiStringUtils.GetVisibleLength(line).ShouldBeLessThanOrEqualTo(windowWidth, label);
          }
        }
      }

      await Task.CompletedTask;
    }

    private static void ConfigureDrop(TableBuilder tableBuilder)
    {
      _ = tableBuilder
        .AddKeyColumn("Id")
        .AddTextColumn("Title")
        .AddOptionalColumn("Lst", ColumnDrop.Last)
        .AddOptionalColumn("Fst", ColumnDrop.First)
        .AddOptionalColumn("Ltr", ColumnDrop.Later)
        .AddOptionalColumn("Nxt", ColumnDrop.Next)
        .AddRow(KeyCell, TitleCell, LastCell, FirstCell, LaterCell, NextCell);
    }

    private static Table DropTable()
    {
      TableBuilder tableBuilder = new();
      ConfigureDrop(tableBuilder);
      return tableBuilder.Build();
    }

    private static void AssertVisible(Table table, int width, bool first, bool next, bool later, bool last)
    {
      string[] lines = table.Render(width);
      string label = $"width {width}";
      lines.Length.ShouldBeGreaterThan(0, label);
      string row = AnsiStringUtils.StripAnsiCodes(lines[3]);
      row.ShouldContain(KeyCell, Case.Sensitive, label);
      row.ShouldContain(TitleCell, Case.Sensitive, label);
      row.Contains(FirstCell, StringComparison.Ordinal).ShouldBe(first, $"{label} First");
      row.Contains(NextCell, StringComparison.Ordinal).ShouldBe(next, $"{label} Next");
      row.Contains(LaterCell, StringComparison.Ordinal).ShouldBe(later, $"{label} Later");
      row.Contains(LastCell, StringComparison.Ordinal).ShouldBe(last, $"{label} Last");
      foreach (string line in lines)
      {
        AnsiStringUtils.GetVisibleLength(line).ShouldBeLessThanOrEqualTo(width, label);
      }
    }

    private static void AssertOptions(TableColumn tableColumn, Alignment alignment, int? minWidth, int maxWidth, TruncateMode truncateMode)
    {
      tableColumn.Alignment.ShouldBe(alignment, tableColumn.Header);
      tableColumn.MinWidth.ShouldBe(minWidth, tableColumn.Header);
      tableColumn.MaxWidth.ShouldBe(maxWidth, tableColumn.Header);
      tableColumn.TruncateMode.ShouldBe(truncateMode, tableColumn.Header);
    }

    private static string[] OutputLines(string output)
      => [.. output.Split('\n').Select(line => line.TrimEnd('\r')).Where(line => line.Length > 0)];
  }

} // namespace TimeWarp.Terminal.Tests.Core.TableWidgetColumnRoles
#endregion
