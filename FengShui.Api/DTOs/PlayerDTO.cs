//---a player the way the api hands it back
namespace FengShui.Api.DTOs;

/// <summary>
/// a player as the api returns them
/// </summary>
public class PlayerDTO
{
    /// <summary>player id</summary>
    public int Id { get; set; }
    /// <summary>the name they go by</summary>
    public string? Name { get; set; }
    /// <summary>their email</summary>
    public string? Email { get; set; }
    /// <summary>only sent right after signing up or logging in, goes in the X-Api-Key header</summary>
    public string? ApiKey { get; set; }
}