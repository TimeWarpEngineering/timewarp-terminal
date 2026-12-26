namespace TimeWarp.Terminal;

#region Purpose
// Layout measures each widget before assigning its final cell width.
#endregion

#region Design
// MinWidth sets a floor on flex shrink so a widget cannot silently disappear.
// Flexbox has already considered Width when it assigns the box. RenderExact
// ignores Width so a shrinking widget cannot push its neighbors out of place.
#endregion

/// <summary>A terminal widget that can occupy a layout box.</summary>
public interface IWidget
{
  /// <summary>The smallest usable width in cells.</summary>
  int MinWidth { get; }

  /// <summary>The preferred width in cells before flex sizing.</summary>
  int NaturalWidth { get; }

  /// <summary>An optional explicit width that flex sizing may override.</summary>
  int? Width => null;

  /// <summary>Render each line at exactly the assigned width, ignoring any explicit width.</summary>
  /// <param name="width">Assigned cell count, at least <see cref="MinWidth"/>.</param>
  string[] RenderExact(int width);
}
