namespace TimeWarp.Terminal;

#region Purpose
// Table widget: renders formatted columnar data with headers, alignment, borders, and width management.
#endregion

#region Design
// AnsiStringUtils.TruncateWithEllipsis preserves cell styling and keeps the ellipsis plain.
// AlignCell pads the remaining column when a wide grapheme cannot fit at the cut.
// Width measurement lives in table-widget.widths.cs. Row rendering lives in table-widget.layout.cs.
// The drop check counts wrapping text with an explicit MinWidth at its floor.
// Columns and Rows stay intact.
// RenderNatural sizes every column to its content width, capped by MaxWidth. It does not
// shrink, drop, or grow, and MinWidth does not widen a column. Render(int) still
// fits the explicit width, including shrink, drop, and grow.
#endregion

/// <summary>
/// Represents a table widget for rendering formatted columnar data with headers, alignment, and borders.
/// </summary>
/// <example>
/// <code>
/// // Simple table via builder
/// terminal.WriteTable(t => t
///     .AddColumn("Name")
///     .AddColumn("Stars", Alignment.Right)
///     .AddColumn("Description")
///     .AddRow("CleanArchitecture", "16.5k", "Clean Architecture template")
///     .AddRow("GuardClauses", "3.2k", "Guard clause library"));
/// </code>
/// </example>
public sealed partial class Table : IWidget
{
  internal Table() { }

  private readonly List<TableColumn> ColumnsList = [];
  private readonly List<string[]> RowsList = [];

  /// <summary>
  /// Gets the columns defined for this table.
  /// </summary>
  public IReadOnlyList<TableColumn> Columns => ColumnsList;

  /// <summary>
  /// Gets the data rows in this table.
  /// </summary>
  public IReadOnlyList<string[]> Rows => RowsList;

  /// <summary>
  /// Gets or sets the border style for the table.
  /// Defaults to <see cref="BorderStyle.Square"/>.
  /// </summary>
  [TypeStemIdentifier("Public contract name; a type-stem rename would break callers.")]
  public BorderStyle Border { get; set; } = BorderStyle.Square;

  /// <summary>
  /// Gets or sets a value indicating whether to display the header row.
  /// Defaults to <c>true</c>.
  /// </summary>
  public bool ShowHeaders { get; set; } = true;

  /// <summary>
  /// Gets or sets a value indicating whether to display separator lines between data rows.
  /// Defaults to <c>false</c>.
  /// </summary>
  public bool ShowRowSeparators { get; set; }

  /// <summary>
  /// Gets or sets the ANSI color code for the border.
  /// If null, uses the terminal default color.
  /// </summary>
  public string? BorderColor { get; set; }

  /// <summary>
  /// Adds a column with the specified header and default left alignment.
  /// </summary>
  /// <param name="header">The column header text.</param>
  /// <returns>This table for method chaining.</returns>
  internal Table AddColumn(string header)
  {
    ColumnsList.Add(new TableColumn(header));
    return this;
  }

  /// <summary>
  /// Adds a column with the specified header and alignment.
  /// </summary>
  /// <param name="header">The column header text.</param>
  /// <param name="alignment">The column alignment.</param>
  /// <returns>This table for method chaining.</returns>
  internal Table AddColumn(string header, Alignment alignment)
  {
    ColumnsList.Add(new TableColumn(header, alignment));
    return this;
  }

  /// <summary>
  /// Adds a pre-configured column to the table.
  /// </summary>
  /// <param name="tableColumn">The column to add.</param>
  /// <returns>This table for method chaining.</returns>
  internal Table AddColumn(TableColumn tableColumn)
  {
    ArgumentNullException.ThrowIfNull(tableColumn);
    ColumnsList.Add(tableColumn);
    return this;
  }

  /// <summary>
  /// Adds multiple columns with the specified headers.
  /// </summary>
  /// <param name="headers">The column header texts.</param>
  /// <returns>This table for method chaining.</returns>
  internal Table AddColumns(params string[] headers)
  {
    ArgumentNullException.ThrowIfNull(headers);

    foreach (string header in headers)
    {
      ColumnsList.Add(new TableColumn(header));
    }

    return this;
  }

  /// <summary>
  /// Adds multiple pre-configured columns to the table.
  /// </summary>
  /// <param name="columns">The columns to add.</param>
  /// <returns>This table for method chaining.</returns>
  internal Table AddColumns(params TableColumn[] columns)
  {
    ArgumentNullException.ThrowIfNull(columns);
    ColumnsList.AddRange(columns);
    return this;
  }

  /// <summary>
  /// Adds a row of data to the table.
  /// </summary>
  /// <param name="cells">The cell values for the row. Can include ANSI color codes.</param>
  /// <returns>This table for method chaining.</returns>
  /// <remarks>
  /// If fewer cells are provided than columns, remaining cells will be empty.
  /// If more cells are provided than columns, extra cells are ignored.
  /// </remarks>
  internal Table AddRow(params string[] cells)
  {
    ArgumentNullException.ThrowIfNull(cells);
    RowsList.Add(cells);
    return this;
  }

  /// <summary>
  /// Renders the table to an array of strings (one per line).
  /// </summary>
  /// <param name="terminalWidth">The available width in terminal cells, including borders, padding and separators.</param>
  /// <returns>
  /// The rendered lines, or an empty array if no columns are visible or the available width
  /// cannot accommodate the table framing and one cell per remaining column.
  /// </returns>
  /// <remarks>
  /// <para>
  /// For the drop decision, count wrapping <see cref="ColumnRole.Text"/> columns with an explicit
  /// <see cref="TableColumn.MinWidth"/> at their floor and all other columns at natural width.
  /// If the table is still too wide, remove optional columns for this render in
  /// <see cref="ColumnDrop"/> order, keeping at least one column.
  /// </para>
  /// <para>
  /// Keys start at natural width. Content columns shrink from natural width toward their
  /// <see cref="TableColumn.MinWidth"/> floors. Text columns start at their floors and share
  /// spare cells evenly up to <see cref="TableColumn.MaxWidth"/>, with extra cells going left.
  /// If the floors still do not fit, keys shrink to one cell before content and text columns
  /// shrink below their floors to one cell each.
  /// </para>
  /// This method fits the explicit width even when output is redirected.
  /// Use <see cref="RenderNatural"/> for content width with no window to fill.
  /// </remarks>
  public string[] Render(int terminalWidth = 80)
  {
    return RenderMeasured(CalculateColumnWidths(terminalWidth));
  }

  /// <summary>
  /// Renders the table at its natural width.
  /// </summary>
  /// <returns>The rendered table lines. Empty when the table has no visible columns.</returns>
  /// <remarks>
  /// Each column takes the width of its widest data line or visible header, capped by
  /// <see cref="TableColumn.MaxWidth"/>. Columns with no positive width are omitted.
  /// Content wider than that cap wraps when <see cref="TableColumn.WordWrap"/> is set and is
  /// truncated otherwise. Columns are not shrunk, truncated
  /// to a window, or removed by <see cref="TableColumn.ColumnDrop"/>.
  /// <see cref="TableColumn.MinWidth"/> and <see cref="ColumnRole.Text"/>
  /// add no width. <see cref="Render(int)"/> still fits an explicit width.
  /// </remarks>
  public string[] RenderNatural()
  {
    return RenderMeasured(SelectVisibleColumns());
  }

  private string[] RenderMeasured(List<VisibleColumn> visible)
  {
    if (visible.Count == 0)
    {
      return [];
    }

    if (Border == BorderStyle.None)
    {
      return RenderWithoutBorder(visible);
    }

    return RenderWithBorder(visible);
  }

}
