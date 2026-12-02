namespace FengShui.Client.Services;

/// <summary>
/// who is playing right now, it lasts as long as the browser tab stays connected
/// </summary>
public class PlayerSession
{
    /// <summary>the player's id from the api</summary>
    public int? PlayerId { get; private set; }

    /// <summary>the name they signed up with</summary>
    public string? Name { get; private set; }

    /// <summary>the key sent in the X-Api-Key header on every request</summary>
    public string? ApiKey { get; private set; }

    /// <summary>true once they've signed up</summary>
    public bool IsSignedIn => ApiKey != null;

    /// <summary>
    /// remembers the player after sign-up
    /// </summary>
    public void SignIn(int playerId, string name, string apiKey)
    {
        PlayerId = playerId;
        Name = name;
        ApiKey = apiKey;
    }

    /// <summary>
    /// forgets the player, the next request needs a new sign-up
    /// </summary>
    public void SignOut()
    {
        PlayerId = null;
        Name = null;
        ApiKey = null;
    }
}
