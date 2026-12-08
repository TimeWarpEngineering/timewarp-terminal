#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// Column configuration model for Table widgets.
#endregion

#region Design
// Shrink false holds the natural width, capped by MaxWidth, while other columns shrink.
// A column that also grows keeps its basis at the grow floor and its minimum at the
// larger of that floor and the natural width.
// DropPriority null is never removed. A higher value is removed first; equal values remove
// the rightmost column. The render omits a dropped column. The column and its cells stay
// on the table and appear again when the terminal is wide enough.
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
/// var column = new TableColumn("Description")
/// {
///     MaxWidth = 30,
///     HeaderColor = AnsiColors.Cyan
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
  /// Gets or sets the minimum width for the column.
  /// If set, the column will not shrink below this width when fitting to terminal width.
  /// If null, defaults to 2 so a truncated cell can show one content column plus the ellipsis marker (U+2026).
  /// </summary>
  public int? MinWidth { get; set; }

  /// <summary>
  /// Gets or sets the maximum width for the column.
  /// If set, content exceeding this width wraps when <see cref="WordWrap"/> is set and is truncated otherwise.
  /// If null, the column auto-sizes to fit content.
  /// </summary>
  public int? MaxWidth { get; set; }

  /// <summary>
  /// Gets or sets the ANSI color code for the header text.
  /// If null, uses the terminal default color.
  /// </summary>
  /// <example>
  /// <code>
  /// column.HeaderColor = AnsiColors.Cyan;
  /// column.HeaderColor = AnsiColors.BrightYellow;
  /// </code>
  /// </example>
  public string? HeaderColor { get; set; }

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
  /// Gets or sets whether this column should grow to fill remaining terminal width.
  /// Multiple growing columns share remaining space evenly.
  /// Defaults to <c>false</c>.
  /// </summary>
  /// <remarks>
  /// A growing column's basis is its floor: the larger of the default minimum column
  /// width and <see cref="MinWidth"/>. When <see cref="Shrink"/> is <see langword="true"/>,
  /// the minimum is that same floor. Several growing columns share the remaining cells
  /// evenly, and extra cells go to the columns on the left. The column stays at that
  /// floor while other shrinkable columns give up space.
  /// When <see cref="Shrink"/> is <see langword="false"/>, the basis stays at the floor
  /// and the minimum is the larger of the floor and the natural width, already capped
  /// by <see cref="MaxWidth"/>. The column keeps that natural width while a shrinkable
  /// neighbor is still above its own floor. The even split is unchanged when the natural
  /// width fits inside the share.
  /// The column narrows below the floor only in the last pass, when the floors themselves
  /// do not fit, and not below one cell. <see cref="MaxWidth"/> still caps the width.
  /// </remarks>
  public bool Grow { get; set; }

  /// <summary>
  /// Gets or sets whether this column may shrink when the table is wider than the terminal.
  /// Defaults to <see langword="true"/>.
  /// </summary>
  /// <remarks>
  /// <see langword="false"/> keeps the column at its natural content width, capped by
  /// <see cref="MaxWidth"/>, while a shrinkable column can still narrow to its floor.
  /// Combined with <see cref="Grow"/>, the basis stays at the grow floor and the minimum
  /// is the larger of that floor and the natural width.
  /// When the row is still wider than the terminal, shrinkable columns stay at their
  /// floors and these columns shrink down to one cell. When the floors alone do not fit,
  /// these columns stay at one cell and only the shrinkable columns narrow below their
  /// floors. None is taken below one cell. When one cell per remaining column does not
  /// fit, or the border and padding alone are wider than the terminal, the table renders
  /// no lines.
  /// </remarks>
  public bool Shrink { get; set; } = true;

  /// <summary>
  /// Gets or sets the order in which this column is removed when the table is wider than the terminal.
  /// <see langword="null"/>, the default, means the column is never removed.
  /// </summary>
  /// <remarks>
  /// Higher values are removed first, one column at a time, before any remaining column is shrunk
  /// or truncated. Equal values remove the rightmost column first. Dropping stops while one column
  /// remains, and that column shrinks to the terminal. A removed column is absent from the header,
  /// the rows, and the borders for that render. <see cref="Table.Columns"/> and
  /// <see cref="Table.Rows"/> keep every column and cell, and a wider render shows the column again.
  /// </remarks>
  /// <example>
  /// <code>
  /// new TableBuilder()
  ///     .AddColumn(new TableColumn("Name") { Shrink = false })
  ///     .AddColumn(new TableColumn("Path") { DropPriority = 1 });
  /// </code>
  /// </example>
  public int? DropPriority { get; set; }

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
#endregion
