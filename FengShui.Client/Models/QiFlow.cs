namespace FengShui.Client.Models;

/// <summary>
/// how qi moves through a room, from the api's breadth-first search
/// </summary>
public class QiFlow
{
    /// <summary>the shortest way from the door to the window</summary>
    public List<Square> Path { get; set; } = new List<Square>();
    /// <summary>free squares qi can never get to</summary>
    public List<Square> Stuck { get; set; } = new List<Square>();
    /// <summary>true if qi gets from the door to the window at all</summary>
    public bool ReachesWindow { get; set; }
}

/// <summary>
/// one square of the room
/// </summary>
public class Square
{
    /// <summary>column, from 1</summary>
    public int Col { get; set; }
    /// <summary>row, from 1</summary>
    public int Row { get; set; }
}
