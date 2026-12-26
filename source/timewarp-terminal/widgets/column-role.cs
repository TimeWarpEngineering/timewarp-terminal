namespace TimeWarp.Terminal;

#region Purpose
// A table column has one width policy, independent of its optional drop rank.
#endregion

#region Design
// Content is zero so ordinary columns keep their natural width when space permits.
#endregion

/// <summary>How a table column shares the available width.</summary>
public enum ColumnRole
{
  /// <summary>Use the natural width and shrink toward the minimum when space is tight.</summary>
  Content,

  /// <summary>Keep the natural width until content and text columns reach their floors.</summary>
  Key,

  /// <summary>Share spare cells evenly with other text columns, starting at the minimum.</summary>
  Text
}
