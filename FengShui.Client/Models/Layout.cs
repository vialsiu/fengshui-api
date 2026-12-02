namespace FengShui.Client.Models;

/// <summary>
/// a saved arrangement of furniture in a room
/// </summary>
public class Layout
{
    /// <summary>its id</summary>
    public int Id { get; set; }
    /// <summary>start for the client's own mess, saved for the player's work</summary>
    public string? Kind { get; set; }
    /// <summary>its name</summary>
    public string? Name { get; set; }
    /// <summary>which room</summary>
    public int RoomId { get; set; }
    /// <summary>which request, if any</summary>
    public int? RequestId { get; set; }
    /// <summary>every piece in it</summary>
    public List<Placement> Placements { get; set; } = new List<Placement>();
}

/// <summary>
/// one piece of furniture in the room, col and row are its top-left half-square
/// </summary>
public class Placement
{
    /// <summary>the furniture code</summary>
    public string? Furniture { get; set; }
    /// <summary>column of its top-left corner, from 1</summary>
    public int Col { get; set; }
    /// <summary>row of its top-left corner, from 1</summary>
    public int Row { get; set; }
    /// <summary>0, 90, 180 or 270</summary>
    public int Rotation { get; set; }
}
