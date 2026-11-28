//----which squares a piece covers, turned pieces swap their width and height
using FengShui.Api.Models;

namespace FengShui.Api.RulesEngine;

/// <summary>
/// sizes and squares for placed furniture, everything in half-squares counted from 1
/// </summary>
public static class Geometry
{
    /// <summary>the only turns a piece can have</summary>
    public static readonly IReadOnlySet<int> Rotations = new HashSet<int> { 0, 90, 180, 270 };

    /// <summary>
    /// how wide and deep a piece is once it's turned
    /// </summary>
    /// <param name="type">the kind of furniture</param>
    /// <param name="rotation">0, 90, 180 or 270</param>
    /// <returns>width and depth in half-squares</returns>
    public static (int Width, int Height) Size(FurnitureType type, int rotation)
    {
        //---a quarter turn swaps the sides, a half turn doesn't
        return rotation is 90 or 270 ? (type.Height, type.Width) : (type.Width, type.Height);
    }

    /// <summary>
    /// every square a placed piece sits on
    /// </summary>
    /// <param name="placement">the piece, with its furniture type set</param>
    /// <returns>each square as a column and a row</returns>
    //------yield hands the squares back one at a time instead of building a whole list first
    //--ref https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/yield
    public static IEnumerable<(int Col, int Row)> Cells(Placement placement)
    {
        var (width, height) = Size(placement.FurnitureType, placement.Rotation);
        for (var col = placement.Col; col < placement.Col + width; col++)
            for (var row = placement.Row; row < placement.Row + height; row++)
                yield return (col, row);
    }

    /// <summary>
    /// true if the whole piece is inside the room
    /// </summary>
    /// <param name="placement">the piece, with its furniture type set</param>
    /// <param name="room">the room</param>
    /// <returns>whether it fits</returns>
    public static bool FitsIn(Placement placement, Room room)
    {
        var (width, height) = Size(placement.FurnitureType, placement.Rotation);
        return placement.Col >= 1
            && placement.Row >= 1
            && placement.Col + width - 1 <= room.Cols
            && placement.Row + height - 1 <= room.Rows;
    }
}