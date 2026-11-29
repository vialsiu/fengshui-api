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
    /// <summary>only shown once right after signing up, goes in the X-Api-Key header</summary>
    public string? ApiKey { get; set; }
}