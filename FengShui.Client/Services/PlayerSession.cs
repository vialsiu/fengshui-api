using System.Security.Cryptography;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace FengShui.Client.Services;

/// <summary>
/// who is playing right now, saved in the browser tab so refreshing or going back doesn't sign them out
/// </summary>
/// <param name="storage">the tab's session storage, encrypted so the key can't be read or changed by hand</param>
//--------ref https://learn.microsoft.com/en-us/aspnet/core/blazor/state-management/protected-browser-storage
public class PlayerSession(ProtectedSessionStorage storage)
{
    private const string StorageKey = "fengshui-player";

    //---------every page asks for the saved player, they all wait on the same read instead of reading it again
    private Task? loading;

    /// <summary>the player's id from the api</summary>
    public int? PlayerId { get; private set; }

    /// <summary>the name they signed up with</summary>
    public string? Name { get; private set; }

    /// <summary>the key sent in the X-Api-Key header on every request</summary>
    public string? ApiKey { get; private set; }

    /// <summary>true once they've signed in</summary>
    public bool IsSignedIn => ApiKey != null;

    /// <summary>
    /// reads the player saved in this tab, safe to call from every page
    /// </summary>
    public Task LoadAsync() => loading ??= ReadAsync();

    /// <summary>
    /// remembers the player after signing in or creating an account
    /// </summary>
    public async Task SignInAsync(int playerId, string name, string apiKey)
    {
        PlayerId = playerId;
        Name = name;
        ApiKey = apiKey;
        await storage.SetAsync(StorageKey, new SavedPlayer(playerId, name, apiKey));
    }

    /// <summary>
    /// forgets the player in memory and in the tab
    /// </summary>
    public async Task SignOutAsync()
    {
        PlayerId = null;
        Name = null;
        ApiKey = null;
        await storage.DeleteAsync(StorageKey);
    }

    private async Task ReadAsync()
    {
        try
        {
            var saved = await storage.GetAsync<SavedPlayer>(StorageKey);
            if (saved.Success && saved.Value != null)
            {
                PlayerId = saved.Value.PlayerId;
                Name = saved.Value.Name;
                ApiKey = saved.Value.ApiKey;
            }
        }
        catch (CryptographicException)
        {
            //----saved by an older run with different encryption keys, just forget it
            await storage.DeleteAsync(StorageKey);
        }
    }

    //------what gets saved in the tab, a record because it's only ever read whole
    private record SavedPlayer(int PlayerId, string Name, string ApiKey);
}
