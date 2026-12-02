namespace FengShui.Client.Models;

/// <summary>
/// a client asking for one of their rooms to be fixed
/// </summary>
public class ClientRequest
{
    /// <summary>the request's id</summary>
    public int Id { get; set; }
    /// <summary>which client asked</summary>
    public int ClientId { get; set; }
    /// <summary>the client's name</summary>
    public string? ClientName { get; set; }
    /// <summary>the room to fix</summary>
    public int RoomId { get; set; }
    /// <summary>the room's name</summary>
    public string? RoomName { get; set; }
    /// <summary>what's wrong in their life, like sleep or money</summary>
    public string? Concern { get; set; }
    /// <summary>what they said</summary>
    public string? Quote { get; set; }
    /// <summary>anything they did before you arrived</summary>
    public string? Note { get; set; }
    /// <summary>the furniture they own for this room</summary>
    public List<InventoryItem> Inventory { get; set; } = new List<InventoryItem>();
}

/// <summary>
/// how many of one kind of furniture the client owns
/// </summary>
public class InventoryItem
{
    /// <summary>the furniture code, like bed</summary>
    public string? Furniture { get; set; }
    /// <summary>how many they own</summary>
    public int Owned { get; set; }
}
