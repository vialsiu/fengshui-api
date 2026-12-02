//---what someone sends to log back in
namespace FengShui.Api.DTOs;

/// <summary>
/// an email and password to log in with
/// </summary>
public class PlayerLoginDTO
{
    /// <summary>the email they signed up with</summary>
    public string? Email { get; set; }
    /// <summary>their password</summary>
    public string? Password { get; set; }
}
