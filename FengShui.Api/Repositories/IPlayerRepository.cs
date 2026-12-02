//--players are found by the api key they send in the X-Api-Key header
using FengShui.Api.Models;

namespace FengShui.Api.Repositories;

/// <summary>
///---- storage for players
/// </summary>
public interface IPlayerRepository : IRepository<Player>
{
    /// <summary>
    ///--- the player who owns an api key
    /// </summary>
    /// <param name="apiKey">the key from the header</param>
    /// <returns>the player, or null if the key isn't anyone's</returns>
    Task<Player?> GetByApiKeyAsync(string apiKey);

    /// <summary>
    ///------ the player with an email, used to log in and to stop the same email signing up twice
    /// </summary>
    /// <param name="email">the email, already lowercase</param>
    /// <returns>the player, or null if nobody has it</returns>
    Task<Player?> GetByEmailAsync(string email);
}