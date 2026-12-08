#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// Fluent builder for configuring and constructing Table widgets.
#endregion

#region Design
// AddRow uses params string[] because rows are ordered, homogeneous positional data
// that maps 1:1 to already-defined columns. A row builder (.AddRow(r => r.Cell("x")))
// would add ceremony with no benefit — same positional semantics, more typing,
// no new information. Use params for filling slots, builder methods for named configuration.
#endregion

/// <summary>
/// Fluent builder for creating <see cref="Table"/> instances.
/// </summary>
/// <example>
/// <code>
/// var table = new TableBuilder()
///     .AddColumn("Name")
///     .AddColumn("Stars", Alignment.Right)
///     .AddRow("CleanArchitecture", "16.5k")
///     .Border(BorderStyle.Rounded)
///     .Build();
/// </code>
/// </example>
public sealed class TableBuilder : IBuilder<Table>
{
  private readonly Table Table = new();

  /// <summary>
  /// Adds a column with the specified header.
  /// </summary>
  /// <param name="header">The column header text.</param>
  /// <returns>This builder for method chaining.</returns>
  public TableBuilder AddColumn(string header)
  {
    _ = Table.AddColumn(header);
    return this;
  }

  /// <summary>
  /// Adds a column with the specified header and alignment.
  /// </summary>
  /// <param name="header">The column header text.</param>
  /// <param name="alignment">The column alignment.</param>
  /// <returns>This builder for method chaining.</returns>
  public TableBuilder AddColumn(string header, Alignment alignment)
  {
    _ = Table.AddColumn(header, alignment);
    return this;
  }

  /// <summary>
  /// Adds a pre-configured column to the table.
  /// </summary>
  /// <param name="column">The column to add.</param>
  /// <returns>This builder for method chaining.</returns>
  public TableBuilder AddColumn([TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] TableColumn column)
  {
    _ = Table.AddColumn(column);
    return this;
  }

  /// <summary>
  /// Adds a key column that always keeps its content width.
  /// </summary>
  /// <remarks>
  /// Sets <see cref="TableColumn.Shrink"/> to <see langword="false"/>. <see cref="TableColumn.Grow"/>
  /// stays <see langword="false"/> and <see cref="TableColumn.DropPriority"/> stays <see langword="null"/>.
  /// Use it for identifiers such as <c>Repo</c>, <c>Id</c>, <c>#</c>, <c>Package</c>, or <c>Version</c>.
  /// Cells stay on one line by default; a wrapped neighbor makes the row taller and the key stays at the top.
  /// </remarks>
  /// <param name="header">The column header text.</param>
  /// <param name="alignment">The column alignment.</param>
  /// <param name="minWidth">The minimum column width, or <see langword="null"/> for the default.</param>
  /// <param name="maxWidth">The maximum column width, or <see langword="null"/> to fit content.</param>
  /// <param name="truncateMode">Where the ellipsis goes when content is truncated.</param>
  /// <param name="wordWrap">Whether data cells wrap to the column width instead of truncating. Sets <see cref="TableColumn.WordWrap"/>.</param>
  /// <param name="maxLines">The most lines a data cell may take, or <see langword="null"/> for no limit. Sets <see cref="TableColumn.MaxLines"/>.</param>
  /// <returns>This builder for method chaining.</returns>
  /// <exception cref="ArgumentException"><paramref name="header"/> is empty.</exception>
  /// <exception cref="ArgumentNullException"><paramref name="header"/> is <see langword="null"/>.</exception>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxLines"/> is less than 1.</exception>
  public TableBuilder AddKeyColumn(
    string header,
    Alignment alignment = Alignment.Left,
    int? minWidth = null,
    int? maxWidth = null,
    TruncateMode truncateMode = TruncateMode.End,
    bool wordWrap = false,
    int? maxLines = null)
  {
    TableColumn tableColumn = CreateColumn(header, alignment, minWidth, maxWidth, truncateMode, wordWrap, maxLines);
    tableColumn.Shrink = false;
    return AddColumn(tableColumn);
  }

  /// <summary>
  /// Adds the primary free-text column, which grows into spare width and wraps onto more lines when narrow.
  /// </summary>
  /// <remarks>
  /// Sets <see cref="TableColumn.Grow"/> to <see langword="true"/>. <see cref="TableColumn.Shrink"/>
  /// stays <see langword="true"/> and <see cref="TableColumn.DropPriority"/> stays <see langword="null"/>.
  /// Use it for one column such as <c>Title</c>, <c>Task</c>, or <c>Message</c>. For a second
  /// free-text column, use <see cref="AddContentColumn"/>. Cells wrap by default
  /// (<see cref="TableColumn.WordWrap"/> is <see langword="true"/>); pass <c>wordWrap: false</c> for
  /// one truncated line, such as a file path with <see cref="TruncateMode.Start"/>, or <c>maxLines</c> to cap the height.
  /// </remarks>
  /// <param name="header">The column header text.</param>
  /// <param name="alignment">The column alignment.</param>
  /// <param name="minWidth">The minimum column width, or <see langword="null"/> for the default.</param>
  /// <param name="maxWidth">The maximum column width, or <see langword="null"/> to fit content.</param>
  /// <param name="truncateMode">Where the ellipsis goes when content is truncated.</param>
  /// <param name="wordWrap">Whether data cells wrap to the column width instead of truncating. Sets <see cref="TableColumn.WordWrap"/>.</param>
  /// <param name="maxLines">The most lines a data cell may take, or <see langword="null"/> for no limit. Sets <see cref="TableColumn.MaxLines"/>.</param>
  /// <returns>This builder for method chaining.</returns>
  /// <exception cref="ArgumentException"><paramref name="header"/> is empty.</exception>
  /// <exception cref="ArgumentNullException"><paramref name="header"/> is <see langword="null"/>.</exception>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxLines"/> is less than 1.</exception>
  public TableBuilder AddTextColumn(
    string header,
    Alignment alignment = Alignment.Left,
    int? minWidth = null,
    int? maxWidth = null,
    TruncateMode truncateMode = TruncateMode.End,
    bool wordWrap = true,
    int? maxLines = null)
  {
    TableColumn tableColumn = CreateColumn(header, alignment, minWidth, maxWidth, truncateMode, wordWrap, maxLines);
    tableColumn.Grow = true;
    return AddColumn(tableColumn);
  }

  /// <summary>
  /// Adds a free-text column that keeps its content width without claiming spare width.
  /// </summary>
  /// <remarks>
  /// Sets <see cref="TableColumn.Grow"/> to <see langword="false"/> and <see cref="TableColumn.Shrink"/>
  /// to <see langword="true"/>. <see cref="TableColumn.DropPriority"/> stays <see langword="null"/>.
  /// The column wraps only when the terminal is narrower than its content. Use it for a second
  /// free-text column beside <see cref="AddTextColumn"/>, so two growing columns do not split the
  /// spare width evenly and clip the longer cell. Cells wrap by default; pass <c>wordWrap: false</c>
  /// to truncate to one line instead.
  /// </remarks>
  /// <param name="header">The column header text.</param>
  /// <param name="alignment">The column alignment.</param>
  /// <param name="minWidth">The minimum column width, or <see langword="null"/> for the default.</param>
  /// <param name="maxWidth">The maximum column width, or <see langword="null"/> to fit content.</param>
  /// <param name="truncateMode">Where the ellipsis goes when content is truncated.</param>
  /// <param name="wordWrap">Whether data cells wrap to the column width instead of truncating. Sets <see cref="TableColumn.WordWrap"/>.</param>
  /// <param name="maxLines">The most lines a data cell may take, or <see langword="null"/> for no limit. Sets <see cref="TableColumn.MaxLines"/>.</param>
  /// <returns>This builder for method chaining.</returns>
  /// <exception cref="ArgumentException"><paramref name="header"/> is empty.</exception>
  /// <exception cref="ArgumentNullException"><paramref name="header"/> is <see langword="null"/>.</exception>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxLines"/> is less than 1.</exception>
  public TableBuilder AddContentColumn(
    string header,
    Alignment alignment = Alignment.Left,
    int? minWidth = null,
    int? maxWidth = null,
    TruncateMode truncateMode = TruncateMode.End,
    bool wordWrap = true,
    int? maxLines = null)
  {
    TableColumn tableColumn = CreateColumn(header, alignment, minWidth, maxWidth, truncateMode, wordWrap, maxLines);
    tableColumn.Grow = false;
    tableColumn.Shrink = true;
    return AddColumn(tableColumn);
  }

  /// <summary>
  /// Adds an optional column that is removed whole at its <see cref="ColumnDrop"/> rank when the table is too wide.
  /// </summary>
  /// <remarks>
  /// Sets <see cref="TableColumn.DropPriority"/> to <c>(int)<paramref name="drop"/></c>, or leaves it
  /// <see langword="null"/> for <see cref="ColumnDrop.None"/> so the column is never removed. Optional columns
  /// are removed in the order <see cref="ColumnDrop.First"/>, <see cref="ColumnDrop.Next"/>,
  /// <see cref="ColumnDrop.Later"/>, then <see cref="ColumnDrop.Last"/>, before any remaining column shrinks.
  /// Redirected output from <see cref="TerminalTableExtensions"/> renders at natural width and drops nothing.
  /// </remarks>
  /// <param name="header">The column header text.</param>
  /// <param name="drop">The rank at which the column is removed.</param>
  /// <param name="alignment">The column alignment.</param>
  /// <param name="minWidth">The minimum column width, or <see langword="null"/> for the default.</param>
  /// <param name="maxWidth">The maximum column width, or <see langword="null"/> to fit content.</param>
  /// <param name="truncateMode">Where the ellipsis goes when content is truncated.</param>
  /// <param name="wordWrap">Whether data cells wrap to the column width instead of truncating. Sets <see cref="TableColumn.WordWrap"/>.</param>
  /// <param name="maxLines">The most lines a data cell may take, or <see langword="null"/> for no limit. Sets <see cref="TableColumn.MaxLines"/>.</param>
  /// <returns>This builder for method chaining.</returns>
  /// <exception cref="ArgumentException"><paramref name="header"/> is empty.</exception>
  /// <exception cref="ArgumentNullException"><paramref name="header"/> is <see langword="null"/>.</exception>
  /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxLines"/> is less than 1.</exception>
  public TableBuilder AddOptionalColumn(
    string header,
    [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] ColumnDrop drop,
    Alignment alignment = Alignment.Left,
    int? minWidth = null,
    int? maxWidth = null,
    TruncateMode truncateMode = TruncateMode.End,
    bool wordWrap = false,
    int? maxLines = null)
  {
    TableColumn tableColumn = CreateColumn(header, alignment, minWidth, maxWidth, truncateMode, wordWrap, maxLines);
    tableColumn.DropPriority = drop == ColumnDrop.None ? null : (int)drop;
    return AddColumn(tableColumn);
  }

  private static TableColumn CreateColumn(
    string header,
    Alignment alignment,
    int? minWidth,
    int? maxWidth,
    TruncateMode truncateMode,
    bool wordWrap,
    int? maxLines)
  {
    ArgumentException.ThrowIfNullOrEmpty(header);

    return new TableColumn(header, alignment)
    {
      MinWidth = minWidth,
      MaxWidth = maxWidth,
      TruncateMode = truncateMode,
      WordWrap = wordWrap,
      MaxLines = maxLines
    };
  }

  /// <summary>
  /// Adds multiple columns with the specified headers.
  /// </summary>
  /// <param name="headers">The column header texts.</param>
  /// <returns>This builder for method chaining.</returns>
  public TableBuilder AddColumns(params string[] headers)
  {
    _ = Table.AddColumns(headers);
    return this;
  }

  /// <summary>
  /// Adds multiple pre-configured columns to the table.
  /// </summary>
  /// <param name="columns">The columns to add.</param>
  /// <returns>This builder for method chaining.</returns>
  public TableBuilder AddColumns(params TableColumn[] columns)
  {
    _ = Table.AddColumns(columns);
    return this;
  }

  /// <summary>
  /// Adds a row of data to the table.
  /// </summary>
  /// <param name="cells">The cell values for the row.</param>
  /// <returns>This builder for method chaining.</returns>
  public TableBuilder AddRow(params string[] cells)
  {
    _ = Table.AddRow(cells);
    return this;
  }

  /// <summary>
  /// Sets the border style for the table.
  /// </summary>
  /// <param name="style">The border style to use.</param>
  /// <returns>This builder for method chaining.</returns>
  public TableBuilder Border([TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")] BorderStyle style)
  {
    Table.Border = style;
    return this;
  }

  /// <summary>
  /// Sets the border color for the table.
  /// </summary>
  /// <param name="color">The ANSI color code to use.</param>
  /// <returns>This builder for method chaining.</returns>
  public TableBuilder BorderColor(string color)
  {
    Table.BorderColor = color;
    return this;
  }

  /// <summary>
  /// Hides the header row.
  /// </summary>
  /// <returns>This builder for method chaining.</returns>
  public TableBuilder HideHeaders()
  {
    Table.ShowHeaders = false;
    return this;
  }

  /// <summary>
  /// Shows separator lines between data rows.
  /// </summary>
  /// <returns>This builder for method chaining.</returns>
  public TableBuilder ShowRowSeparators()
  {
    Table.ShowRowSeparators = true;
    return this;
  }

  /// <summary>
  /// Expands the table to fill the terminal width.
  /// </summary>
  /// <remarks>
  /// Has no effect when the border style is <see cref="BorderStyle.None"/>; borderless tables always render at their natural width.
  /// </remarks>
  /// <returns>This builder for method chaining.</returns>
  public TableBuilder Expand()
  {
    Table.Expand = true;
    return this;
  }

  /// <summary>
  /// Builds a <see cref="Table"/> snapshot of the current builder state.
  /// Each call returns an independent table; mutating the builder afterwards
  /// does not affect previously built tables.
  /// </summary>
  /// <returns>The configured table.</returns>
  public Table Build()
  {
    Table table = new()
    {
      Border = Table.Border,
      BorderColor = Table.BorderColor,
      ShowHeaders = Table.ShowHeaders,
      ShowRowSeparators = Table.ShowRowSeparators,
      Expand = Table.Expand
    };

    // Copy the lists so the snapshot is independent of the builder.
    // TableColumn instances are settings objects and may be shared.
    foreach (TableColumn tableColumn in Table.Columns)
    {
      _ = table.AddColumn(tableColumn);
    }

    foreach (string[] row in Table.Rows)
    {
      _ = table.AddRow(row);
    }

    return table;
  }

  /// <summary>
  /// Builds a <see cref="Table"/> snapshot of the current builder state.
  /// Explicit alternative to <see cref="Build"/>.
  /// </summary>
  /// <returns>The configured table.</returns>
  public Table ToTable() => Build();
}
#endregion
