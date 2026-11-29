//---what the admin sends to add or change a client
namespace FengShui.Api.DTOs;

/// <summary>
/// a new client, or the new details for one
/// </summary>
public class ClientCreateDTO
{
    /// <summary>their name</summary>
    public string? Name { get; set; }
    /// <summary>how old they are</summary>
    public int Age { get; set; }
}