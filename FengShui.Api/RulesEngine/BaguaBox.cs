//------one bagua area and the box of squares it covers in a room
namespace FengShui.Api.RulesEngine;

/// <summary>
/// a bagua area and the squares it covers, all counted from 1 and inclusive
/// </summary>
/// <param name="Area">which life area</param>
/// <param name="FromCol">first column</param>
/// <param name="ToCol">last column</param>
/// <param name="FromRow">first row</param>
/// <param name="ToRow">last row</param>
public record BaguaBox(BaguaArea Area, int FromCol, int ToCol, int FromRow, int ToRow)
{
    /// <summary>
    /// true if a square is inside this box
    /// </summary>
    /// <param name="col">column</param>
    /// <param name="row">row</param>
    /// <returns>whether it's inside</returns>
    public bool Contains(int col, int row)
    {
        return col >= FromCol && col <= ToCol && row >= FromRow && row <= ToRow;
    }
}