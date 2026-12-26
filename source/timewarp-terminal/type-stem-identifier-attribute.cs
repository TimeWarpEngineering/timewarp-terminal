#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Reasoned opt-out for a field, property, or parameter whose name cannot follow its type stem.
#endregion

#region Design
// TimeWarp.SourceGenerators matches TypeStemIdentifierAttribute by simple name and skips
// TWA0023 only when the reason is non-empty. System.Console member names and other public
// contract names stay as they are; locals and private parameters take the type stem instead.
#endregion

namespace TimeWarp.Terminal;

[AttributeUsage(
  AttributeTargets.Field | AttributeTargets.Property | AttributeTargets.Parameter,
  AllowMultiple = false,
  Inherited = false)]
internal sealed class TypeStemIdentifierAttribute : Attribute
{
  public TypeStemIdentifierAttribute(string reason)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(reason);
    Reason = reason;
  }

  public string Reason { get; }
}
#endregion
