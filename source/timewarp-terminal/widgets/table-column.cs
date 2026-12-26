namespace TimeWarp.Terminal;

#region Purpose
// Column configuration model for Table widgets.
#endregion

#region Design
// ColumnRole controls width. ColumnDrop controls visibility for this render only.
// Dropped cells stay on the table and return when the terminal is wide enough.
// WordWrap and MaxLines shape rows only. They never change the Flexbox width pass: a column
// wraps inside the width it was given, and the row grows to its tallest cell.
#endregion

/// <summary>
/// Represents a column definition for a <see cref="Table"/> widget.
/// </summary>
/// <example>
/// <code>
/// // Simple column with left alignment
/// var column = new TableColumn("Name");
///
/// // Right-aligned column for numbers
/// var column = new TableColumn("Stars", Alignment.Right);
///
/// // Column with max width and styled header
/// var column = new TableColumn($"{AnsiColors.Cyan}Description{AnsiColors.Reset}")
/// {
///     MaxWidth = 30
/// };
/// </code>
/// </example>
public sealed class TableColumn
{
  /// <summary>
  /// Initializes a new instance of the <see cref="TableColumn"/> class.
  /// </summary>
  public TableColumn()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="TableColumn"/> class with a header.
  /// </summary>
  /// <param name="header">The column header text.</param>
  public TableColumn(string header)
  {
    Header = header;
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="TableColumn"/> class with a header and alignment.
  /// </summary>
  /// <param name="header">The column header text.</param>
  /// <param name="alignment">The column alignment.</param>
  public TableColumn(string header, Alignment alignment)
  {
    Header = header;
    Alignment = alignment;
  }

  /// <summary>
  /// Gets or sets the column header text.
  /// Can include ANSI color codes.
  /// </summary>
  public string Header { get; set; } = string.Empty;

  /// <summary>
  /// Gets or sets the horizontal alignment for column content.
  /// Defaults to <see cref="Alignment.Left"/>.
  /// </summary>
  public Alignment Alignment { get; set; } = Alignment.Left;

  /// <summary>
  /// Gets or sets the preferred floor for content and text columns. The default is two cells.
  /// Content floors range from one cell to the natural width. Text floors are at least
  /// two cells unless <see cref="MaxWidth"/> is smaller. Keys ignore this setting.
  /// See <see cref="Table.Render(int)"/> for how columns shrink below their floors.
  /// </summary>
  public int? MinWidth { get; set; }

  /// <summary>
  /// Gets or sets the maximum width for the column.
  /// If set, content exceeding this width wraps when <see cref="WordWrap"/> is set and is truncated otherwise.
  /// If null, the column auto-sizes to fit content.
  /// </summary>
  public int? MaxWidth { get; set; }

  /// <summary>
  /// Gets or sets where to place the ellipsis when truncating content.
  /// Defaults to <see cref="TruncateMode.End"/>.
  /// </summary>
  /// <example>
  /// <code>
  /// // Show end of path (useful for file paths)
  /// column.TruncateMode = TruncateMode.Start;  // "…timewarp-nuru/feature"
  ///
  /// // Show both start and end
  /// column.TruncateMode = TruncateMode.Middle; // "/home/…feature"
  /// </code>
  /// </example>
  public TruncateMode TruncateMode { get; set; } = TruncateMode.End;

  /// <summary>
  /// Gets or sets the width policy. Defaults to <see cref="ColumnRole.Content"/>.
  /// </summary>
  /// <exception cref="ArgumentOutOfRangeException">The value is not a defined <see cref="ColumnRole"/> member.</exception>
  public ColumnRole ColumnRole
  {
    get;
    set
    {
      if (!Enum.IsDefined(value))
      {
        throw new ArgumentOutOfRangeException(nameof(value));
      }

      field = value;
    }
  }

  /// <summary>
  /// Gets or sets the drop rank. <see cref="ColumnDrop.None"/> keeps the column by default.
  /// Equal ranks drop rightmost first. The last visible column always stays.
  /// </summary>
  /// <exception cref="ArgumentOutOfRangeException">The value is not a defined <see cref="ColumnDrop"/> member.</exception>
  public ColumnDrop ColumnDrop
  {
    get;
    set
    {
      if (!Enum.IsDefined(value))
      {
        throw new ArgumentOutOfRangeException(nameof(value));
      }

      field = value;
    }
  }

  /// <summary>
  /// Gets or sets whether data cells wrap at word boundaries to the column width instead of truncating.
  /// Defaults to <see langword="false"/>.
  /// </summary>
  /// <remarks>
  /// A wrapped cell takes as many lines as it needs, and the row grows to its tallest cell.
  /// Shorter cells in that row stay at the top. Headers stay on one line and are truncated.
  /// Explicit line breaks (<c>\n</c>, <c>\r\n</c>, <c>\r</c>) always start a new line, even when
  /// this is <see langword="false"/>; each of those lines is then truncated with <see cref="TruncateMode"/>.
  /// ANSI styling and OSC 8 hyperlinks are closed at the end of each cell line, so they never reach
  /// padding or borders. Use <see cref="MaxLines"/> to cap the height of a cell.
  /// </remarks>
  /// <example>
  /// <code>
  /// var column = new TableColumn("Title") { WordWrap = true, MaxLines = 2 };
  /// </code>
  /// </example>
  public bool WordWrap { get; set; }

  /// <summary>
  /// Gets or sets the most lines a data cell may take, or <see langword="null"/> for no limit.
  /// Defaults to <see langword="null"/>.
  /// </summary>
  /// <remarks>
  /// The cap counts both wrapped lines and explicit line breaks. When a cell has more lines, the
  /// text from the last allowed line onward is joined and truncated to the column width, ending
  /// with a plain ellipsis (U+2026). Styling on earlier lines carries into that last line.
  /// </remarks>
  /// <exception cref="ArgumentOutOfRangeException">The value is less than 1.</exception>
  public int? MaxLines
  {
    get;
    set
    {
      if (value is int lines)
      {
        ArgumentOutOfRangeException.ThrowIfLessThan(lines, 1, nameof(value));
      }

      field = value;
    }
  }
}
