#region Design
// Member documentation stays attached to its member inside this region.
#region Purpose
// Integer cell corrections after the Flexbox column-width pass.
#endregion

#region Design
// Flexbox shares free space in fractional cells. Extra cells
// from an even split go to the left columns. The split yields when it
// would put a column under its minimum. A row that is still over the terminal
// loses cells from the widest column and stops at one cell.
#endregion

namespace TimeWarp.Terminal;

public sealed partial class Table
{
  private static int Sum(int[] values)
  {
    int sum = 0;
    for (int i = 0; i < values.Length; i++)
    {
      sum += values[i];
    }

    return sum;
  }

  // Multiple caps can leave a Flexbox row short. Share the gap from left to right.
  private static void DistributeToGrowingColumns(int[] widths, float[] grow, int?[] maximum, int spare)
  {
    while (spare > 0)
    {
      int before = spare;
      for (int slot = 0; slot < widths.Length && spare > 0; slot++)
      {
        if (grow[slot] > 0f && (maximum[slot] is not int cap || widths[slot] < cap))
        {
          widths[slot]++;
          spare--;
        }
      }

      if (spare == before)
      {
        break;
      }
    }
  }

  // Equal flex-grow shares are basis plus an even split. Extra cells go to the left columns.
  // The split yields when a column would fall under its minimum.
  private static void PlaceRemainderLeft(
    int[] widths,
    int[] basis,
    int[] minimum,
    float[] grow,
    int?[] maximum)
  {
    List<int> slots = [];
    int widthSum = 0;
    int basisSum = 0;
    for (int slot = 0; slot < widths.Length; slot++)
    {
      if (grow[slot] <= 0f)
      {
        continue;
      }

      if (maximum[slot] is int maxWidth && widths[slot] >= maxWidth)
      {
        continue;
      }

      if (widths[slot] < basis[slot])
      {
        return;
      }

      slots.Add(slot);
      widthSum += widths[slot];
      basisSum += basis[slot];
    }

    if (slots.Count == 0)
    {
      return;
    }

    int surplus = widthSum - basisSum;
    int per = surplus / slots.Count;
    int remainder = surplus % slots.Count;
    int[] assigned = new int[slots.Count];
    for (int index = 0; index < slots.Count; index++)
    {
      int slot = slots[index];
      int width = basis[slot] + per + (index < remainder ? 1 : 0);
      if (width < minimum[slot])
      {
        return;
      }

      if (maximum[slot] is int maxWidth && width > maxWidth)
      {
        return;
      }

      assigned[index] = width;
    }

    for (int index = 0; index < slots.Count; index++)
    {
      widths[slots[index]] = assigned[index];
    }
  }

  // Takes cells from the widest column, rightmost on a tie, and stops at one cell.
  private static bool TrimToContainer(int[] widths, int excess)
  {
    int guard = excess * widths.Length + 1;
    while (excess > 0 && guard-- > 0)
    {
      int chosen = -1;
      for (int slot = 0; slot < widths.Length; slot++)
      {
        if (widths[slot] <= 1)
        {
          continue;
        }

        if (chosen < 0 || widths[slot] >= widths[chosen])
        {
          chosen = slot;
        }
      }

      if (chosen < 0)
      {
        return false;
      }

      widths[chosen]--;
      excess--;
    }

    return excess <= 0;
  }

  private static int ToCell(float value)
  {
    if (float.IsNaN(value) || float.IsInfinity(value))
    {
      throw new InvalidOperationException($"Layout value '{value}' is not a finite cell width.");
    }

    double rounded = Math.Round(value, MidpointRounding.AwayFromZero);
    if (Math.Abs(value - rounded) > 0.001)
    {
      throw new InvalidOperationException($"Layout value '{value}' is not within 0.001 of an integer cell.");
    }

    return checked((int)rounded);
  }
}
#endregion
