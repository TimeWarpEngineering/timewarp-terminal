#region Design
// Member documentation stays attached to its member inside this region.
namespace TimeWarp.Terminal;

#region Purpose
// Named drop ranks for optional table columns, so call sites do not pass raw DropPriority integers.
#endregion

#region Design
// Values map to TableColumn.DropPriority, where a higher value is removed first.
// Gaps of 100 leave room for a caller that needs a raw priority between two ranks.
// None is the zero value (CA1008) and default(ColumnDrop). It is not a rank: AddOptionalColumn
// leaves DropPriority null for it, so an unset value never makes a column droppable.
#endregion

/// <summary>
/// Named ranks for <see cref="TableBuilder.AddOptionalColumn"/>. Each value is the
/// <see cref="TableColumn.DropPriority"/> the column receives.
/// </summary>
/// <remarks>
/// When a table is wider than the terminal, optional columns are removed whole in the order
/// <see cref="First"/>, <see cref="Next"/>, <see cref="Later"/>, then <see cref="Last"/>,
/// before any remaining column shrinks. Columns with the same rank remove the rightmost first.
/// </remarks>
public enum ColumnDrop
{
  /// <summary>
  /// Not a drop rank. <see cref="TableBuilder.AddOptionalColumn"/> leaves
  /// <see cref="TableColumn.DropPriority"/> <see langword="null"/>, so the column is never removed.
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
#endregion
