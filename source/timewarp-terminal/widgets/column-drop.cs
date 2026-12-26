namespace TimeWarp.Terminal;

#region Purpose
// Named drop ranks for optional table columns.
#endregion

#region Design
// Higher ranks drop first. None keeps the column even when space is tight.
#endregion

/// <summary>Order in which optional table columns disappear.</summary>
/// <remarks>
/// When a table is wider than the terminal, optional columns are removed whole in the order
/// <see cref="First"/>, <see cref="Next"/>, <see cref="Later"/>, then <see cref="Last"/>,
/// before any remaining column shrinks. Columns with the same rank remove the rightmost first.
/// </remarks>
public enum ColumnDrop
{
  /// <summary>
  /// Keep this column at every width.
  /// </summary>
  None = 0,

  /// <summary>
  /// Removed last, after <see cref="Later"/>. The last optional rank to drop.
  /// </summary>
  Last = 100,

  /// <summary>
  /// Removed after <see cref="Next"/>.
  /// </summary>
  Later = 200,

  /// <summary>
  /// Removed after <see cref="First"/>.
  /// </summary>
  Next = 300,

  /// <summary>
  /// Removed before every other rank.
  /// </summary>
  First = 400
}
