//------what someone sends when they sign up
namespace FengShui.Api.DTOs;

/// <summary>
/// what a new player sends to register
/// </summary>
public class PlayerCreateDTO
{
    /// <summary>the name they go by</summary>
    public string? Name { get; set; }
    /// <summary>the email they'll log in with</summary>
    public string? Email { get; set; }
    /// <summary>their password, only ever stored hashed</summary>
    public string? Password { get; set; }
}
