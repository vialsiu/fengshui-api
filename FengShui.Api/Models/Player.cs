//----someone playing the game, they sign up with an email and password and get an api key
namespace FengShui.Api.Models;

/// <summary>
/// a player, their own rooms and the layouts they've saved
/// </summary>
public class Player
{
    /// <summary>player id</summary>
    public int Id { get; set; }
    /// <summary>the name they go by</summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>the email they log in with, stored lowercase, players from before logins existed have none</summary>
    public string? Email { get; set; }
    /// <summary>the hashed password, the real password is never stored</summary>
    public string? PasswordHash { get; set; }
    /// <summary>the key they send in the X-Api-Key header, a new one is made every time they log in</summary>
    public string ApiKey { get; set; } = string.Empty;

    //------one player has many rooms they made themselves
    /// <summary>rooms this player made</summary>
    public ICollection<Room>? Rooms { get; set; } = new List<Room>();
    //---one player has many saved layouts
    /// <summary>layouts this player saved</summary>
    public ICollection<Layout>? Layouts { get; set; } = new List<Layout>();
}
