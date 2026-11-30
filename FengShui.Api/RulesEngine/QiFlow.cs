//--------qi comes in the door and spreads one square at a time, solid furniture stops it, rugs don't
using FengShui.Api.Models;

namespace FengShui.Api.RulesEngine;

/// <summary>
/// traces qi through a room with a breadth-first search from the door
/// </summary>
//----ref https://www.geeksforgeeks.org/dsa/breadth-first-search-or-bfs-for-a-graph/
//------ref https://www.geeksforgeeks.org/dsa/shortest-path-in-a-binary-maze/
public static class QiFlow
{
    //---qi moves up, right, down or left, never diagonally
    private static readonly (int Col, int Row)[] Moves = [(0, -1), (1, 0), (0, 1), (-1, 0)];

    /// <summary>
    /// finds where qi goes in a room with these pieces in it
    /// </summary>
    /// <param name="room">the room</param>
    /// <param name="placements">every piece, with its furniture type set</param>
    /// <returns>the path to the window, the stuck squares, and whether it gets there</returns>
    public static QiFlowResult Trace(Room room, IEnumerable<Placement> placements)
    {
        //------every square a solid piece sits on, a set makes "is this blocked?" a quick lookup
        var blocked = new HashSet<(int Col, int Row)>(
            placements.Where(p => !p.FurnitureType.IsFlat).SelectMany(Geometry.Cells));

        //---how many steps from the door each square is, -1 means qi hasn't got there
        var steps = new int[room.Cols + 1, room.Rows + 1];
        for (var col = 1; col <= room.Cols; col++)
            for (var row = 1; row <= room.Rows; row++)
                steps[col, row] = -1;

        //-----every open square just inside the door is a starting point
        //--ref https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.queue-1
        var queue = new Queue<(int Col, int Row)>();
        foreach (var square in OpeningSquares(room, room.DoorWall, room.DoorFrom, room.DoorTo))
        {
            if (blocked.Contains(square))
                continue;
            steps[square.Col, square.Row] = 0;
            queue.Enqueue(square);
        }

        //--------the breadth-first search: closest squares first, so each square gets its shortest distance
        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var next in Neighbours(room, current))
            {
                if (blocked.Contains(next) || steps[next.Col, next.Row] != -1)
                    continue;
                steps[next.Col, next.Row] = steps[current.Col, current.Row] + 1;
                queue.Enqueue(next);
            }
        }

        //---the closest window square qi got to, if any
        var reachedWindow = OpeningSquares(room, room.WindowWall, room.WindowFrom, room.WindowTo)
            .Where(s => steps[s.Col, s.Row] >= 0)
            .OrderBy(s => steps[s.Col, s.Row])
            .ToList();

        var path = new List<(int Col, int Row)>();
        if (reachedWindow.Count > 0)
        {
            //------walk back downhill from the window, each step one closer to the door, then flip it
            var current = reachedWindow[0];
            path.Add(current);
            while (steps[current.Col, current.Row] > 0)
            {
                current = Neighbours(room, current)
                    .First(n => steps[n.Col, n.Row] == steps[current.Col, current.Row] - 1);
                path.Add(current);
            }
            path.Reverse();
        }

        //-----open squares that still say -1 were never reached
        var stuck = new List<(int Col, int Row)>();
        for (var row = 1; row <= room.Rows; row++)
            for (var col = 1; col <= room.Cols; col++)
                if (steps[col, row] == -1 && !blocked.Contains((col, row)))
                    stuck.Add((col, row));

        return new QiFlowResult(path, stuck, reachedWindow.Count > 0);
    }

    /// <summary>
    /// the squares just inside a door or window, along its wall
    /// </summary>
    /// <param name="room">the room</param>
    /// <param name="wall">which wall it's on</param>
    /// <param name="from">first half-square along the wall</param>
    /// <param name="to">where it stops, not included</param>
    /// <returns>each square just inside the opening</returns>
    public static IEnumerable<(int Col, int Row)> OpeningSquares(Room room, Wall wall, int from, int to)
    {
        for (var along = from; along < to; along++)
        {
            yield return wall switch
            {
                Wall.Top => (along, 1),
                Wall.Bottom => (along, room.Rows),
                Wall.Left => (1, along),
                _ => (room.Cols, along)
            };
        }
    }

    //---the up to 4 squares next to this one that are still inside the room
    private static IEnumerable<(int Col, int Row)> Neighbours(Room room, (int Col, int Row) square)
    {
        foreach (var move in Moves)
        {
            var col = square.Col + move.Col;
            var row = square.Row + move.Row;
            if (col >= 1 && col <= room.Cols && row >= 1 && row <= room.Rows)
                yield return (col, row);
        }
    }
}