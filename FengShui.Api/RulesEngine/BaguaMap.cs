//--------lays the 3x3 bagua over a room, turned so the bottom row is always on the door wall
using FengShui.Api.Models;

namespace FengShui.Api.RulesEngine;

/// <summary>
/// works out where the 9 bagua areas sit in a room
/// </summary>
//----ref https://www.mindbodygreen.com/articles/how-to-use-a-feng-shui-bagua-map
//--ref https://www.coohom.com/article/how-to-place-a-bagua-map-on-your-floor-plan-expert-guide
//-----ref https://feng-shui.maint.lovetoknow.com/Bagua_Map
public static class BaguaMap
{
    //---the bagua as you see it standing in the doorway: first row is the far wall, last row is the door wall
    //------a 2d array, [far to near, left to right]
    //---ref https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/arrays#multidimensional-arrays
    private static readonly BaguaArea[,] Grid =
    {
        { BaguaArea.Wealth, BaguaArea.Fame, BaguaArea.Love },
        { BaguaArea.Family, BaguaArea.Health, BaguaArea.Creativity },
        { BaguaArea.Knowledge, BaguaArea.Career, BaguaArea.HelpfulPeople }
    };

    /// <summary>
    /// the 9 areas for a room, far row first, left to right as seen from the door
    /// </summary>
    /// <param name="room">the room</param>
    /// <returns>9 boxes covering the whole room</returns>
    public static IReadOnlyList<BaguaBox> Boxes(Room room)
    {
        var boxes = new List<BaguaBox>();
        for (var depth = 0; depth < 3; depth++)
        {
            for (var side = 0; side < 3; side++)
            {
                //-----turns "how far from the door, how far to the left" into which third of the grid
                //---e.g. with the door on the left wall you face right, so your left hand points at the top
                //--my own working out, drawn for all 4 door walls, explained in the readme
                //------ref https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/switch-expression
                var (colThird, rowThird) = room.DoorWall switch
                {
                    Wall.Bottom => (side, depth),
                    Wall.Top => (2 - side, 2 - depth),
                    Wall.Left => (2 - depth, side),
                    Wall.Right => (depth, 2 - side),
                    _ => throw new ArgumentOutOfRangeException(nameof(room), "unknown door wall")
                };

                var (fromCol, toCol) = Third(room.Cols, colThird);
                var (fromRow, toRow) = Third(room.Rows, rowThird);
                boxes.Add(new BaguaBox(Grid[depth, side], fromCol, toCol, fromRow, toRow));
            }
        }
        return boxes;
    }

    /// <summary>
    /// which bagua area a square is in
    /// </summary>
    /// <param name="room">the room</param>
    /// <param name="col">column</param>
    /// <param name="row">row</param>
    /// <returns>the area</returns>
    public static BaguaArea AreaAt(Room room, int col, int row)
    {
        return Boxes(room).First(b => b.Contains(col, row)).Area;
    }

    //--------splits a side into 3, a 14 wide room becomes 1-4, 5-9 and 10-14
    private static (int From, int To) Third(int length, int index)
    {
        return (index * length / 3 + 1, (index + 1) * length / 3);
    }
}