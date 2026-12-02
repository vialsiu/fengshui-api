namespace FengShui.Client.Models;

/// <summary>
/// a player as the api sends it back, the key is only there straight after sign-up
/// </summary>
public class Player
{
    /// <summary>the player's id</summary>
    public int Id { get; set; }
    /// <summary>their name</summary>
    public string? Name { get; set; }
    /// <summary>their email</summary>
    public string? Email { get; set; }
    /// <summary>their api key, only sent once</summary>
    public string? ApiKey { get; set; }
}
