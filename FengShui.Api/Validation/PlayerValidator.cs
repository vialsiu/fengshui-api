//--------checks a new player's name, email and password before anything is saved
using System.Net.Mail;
using FengShui.Api.DTOs;

namespace FengShui.Api.Validation;

/// <summary>
/// rules for signing up
/// </summary>
public static class PlayerValidator
{
    /// <summary>longest name, longer ones break the game's header</summary>
    public const int MaxNameLength = 40;
    /// <summary>shortest password</summary>
    public const int MinPasswordLength = 10;

    /// <summary>
    /// checks a sign-up
    /// </summary>
    /// <param name="dto">the new player</param>
    /// <returns>what's wrong, or null if it's fine</returns>
    public static string? Validate(PlayerCreateDTO dto)
    {
        var name = dto.Name?.Trim();
        if (string.IsNullOrEmpty(name))
            return "the name can't be empty";
        if (name.Length > MaxNameLength)
            return $"the name can be at most {MaxNameLength} characters";

        //----MailAddress does the email format check so there's no hand-written regex
        //--ref https://learn.microsoft.com/en-us/dotnet/api/system.net.mail.mailaddress.trycreate
        if (string.IsNullOrWhiteSpace(dto.Email) || !MailAddress.TryCreate(dto.Email.Trim(), out _))
            return "that doesn't look like an email address";

        return ValidatePassword(dto.Password);
    }

    //------the same password rules as my chilldog project
    private static string? ValidatePassword(string? password)
    {
        if (password == null || password.Length < MinPasswordLength)
            return $"the password needs at least {MinPasswordLength} characters";
        if (password.Contains(' '))
            return "the password can't have spaces";
        if (!password.Any(char.IsLower))
            return "the password needs a lowercase letter";
        if (!password.Any(char.IsUpper))
            return "the password needs an uppercase letter";
        if (!password.Any(char.IsDigit))
            return "the password needs a number";
        if (password.All(char.IsLetterOrDigit))
            return "the password needs a symbol";

        return null;
    }
}
