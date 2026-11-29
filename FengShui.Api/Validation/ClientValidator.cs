//--------checks a client before they're saved
using FengShui.Api.DTOs;

namespace FengShui.Api.Validation;

/// <summary>
/// rules for a valid client
/// </summary>
public static class ClientValidator
{
    /// <summary>longest name, it has to fit on a client card</summary>
    public const int MaxNameLength = 40;

    /// <summary>
    /// checks what the admin sent
    /// </summary>
    /// <param name="dto">the client</param>
    /// <returns>what's wrong, or null if it's fine</returns>
    public static string? Validate(ClientCreateDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return "the name can't be empty";
        if (dto.Name.Trim().Length > MaxNameLength)
            return $"the name can be at most {MaxNameLength} characters";

        if (dto.Age < 1 || dto.Age > 120)
            return "the age has to be between 1 and 120";

        return null;
    }
}