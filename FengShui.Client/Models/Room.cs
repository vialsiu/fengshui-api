namespace FengShui.Client.Models;

/// <summary>
/// a room, sizes are in half-squares (25cm)
/// </summary>
public class Room
{
    /// <summary>the room's id</summary>
    public int Id { get; set; }
    /// <summary>its name</summary>
    public string? Name { get; set; }
    /// <summary>bedroom, living or study</summary>
    public string? Kind { get; set; }
    /// <summary>how many half-squares wide</summary>
    public int Cols { get; set; }
    /// <summary>how many half-squares deep</summary>
    public int Rows { get; set; }
    /// <summary>where the door is</summary>
    public Opening? Door { get; set; }
    /// <summary>where the window is</summary>
    public Opening? Window { get; set; }
    /// <summary>which wall faces north</summary>
    public string? NorthWall { get; set; }
}

/// <summary>
/// a door or window, from is the first half-square and to isn't included
/// </summary>
public class Opening
{
    /// <summary>top, bottom, left or right</summary>
    public string? Wall { get; set; }
    /// <summary>first half-square along the wall</summary>
    public int From { get; set; }
    /// <summary>the half-square after the last one</summary>
    public int To { get; set; }
}
