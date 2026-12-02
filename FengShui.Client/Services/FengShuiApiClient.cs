using System.Net;
using System.Net.Http.Json;
using FengShui.Client.Models;

namespace FengShui.Client.Services;

/// <summary>
/// every call the game makes to the fengshui api, pages never touch http themselves
/// </summary>
public class FengShuiApiClient(HttpClient http, PlayerSession session)
{
    //------the header the api's ApiKeyAuthenticationHandler reads
    private const string ApiKeyHeader = "X-Api-Key";

    /// <summary>
    /// makes a new account, it doesn't need a key and sends one back
    /// </summary>
    public Task<Player> SignUpAsync(string name, string email, string password) =>
        SendAsync<Player>(HttpMethod.Post, "api/player", new { name, email, password }, withKey: false);

    /// <summary>
    /// logs in with an email and password, the api sends back a fresh key
    /// </summary>
    public Task<Player> LoginAsync(string email, string password) =>
        SendAsync<Player>(HttpMethod.Post, "api/player/login", new { email, password }, withKey: false);

    /// <summary>
    /// every client request with its inventory
    /// </summary>
    public Task<List<ClientRequest>> GetRequestsAsync() =>
        SendAsync<List<ClientRequest>>(HttpMethod.Get, "api/request");

    /// <summary>
    /// one client request
    /// </summary>
    public Task<ClientRequest> GetRequestAsync(int id) =>
        SendAsync<ClientRequest>(HttpMethod.Get, $"api/request/{id}");

    /// <summary>
    /// how the room looked when the client asked for help
    /// </summary>
    public Task<Layout> GetStartLayoutAsync(int requestId) =>
        SendAsync<Layout>(HttpMethod.Get, $"api/request/{requestId}/layouts/start");

    /// <summary>
    /// a room's size, door and window
    /// </summary>
    public Task<Room> GetRoomAsync(int id) =>
        SendAsync<Room>(HttpMethod.Get, $"api/room/{id}");

    /// <summary>
    /// every kind of furniture with its size
    /// </summary>
    public Task<List<FurnitureType>> GetFurnitureTypesAsync() =>
        SendAsync<List<FurnitureType>>(HttpMethod.Get, "api/furnituretype");

    /// <summary>
    /// where qi flows and gets stuck in a layout, without saving it
    /// </summary>
    public Task<QiFlow> GetQiFlowAsync(int roomId, int? requestId, List<Placement> placements) =>
        SendAsync<QiFlow>(HttpMethod.Post, "api/layout/qiflow", new { roomId, requestId, placements });

    /// <summary>
    /// scores a layout without saving it
    /// </summary>
    public Task<CheckResult> CheckAsync(int roomId, int? requestId, List<Placement> placements) =>
        SendAsync<CheckResult>(HttpMethod.Post, "api/layout/check", new { roomId, requestId, placements });

    /// <summary>
    /// saves a layout so it can be reported on
    /// </summary>
    public Task<Layout> SaveLayoutAsync(string name, int roomId, int? requestId, List<Placement> placements) =>
        SendAsync<Layout>(HttpMethod.Post, "api/layout", new { name, roomId, requestId, placements });

    /// <summary>
    /// every layout this player has saved, newest first
    /// </summary>
    public Task<List<Layout>> GetMyLayoutsAsync() =>
        SendAsync<List<Layout>>(HttpMethod.Get, "api/layout");

    /// <summary>
    /// changes a layout this player saved before, the api answers 204 with nothing in it
    /// </summary>
    public async Task UpdateLayoutAsync(int id, string name, List<Placement> placements)
    {
        using var response = await SendRawAsync(HttpMethod.Put, $"api/layout/{id}", new { name, placements }, withKey: true);
    }

    /// <summary>
    /// the before and after report for a saved layout
    /// </summary>
    public Task<Report> GetReportAsync(int layoutId) =>
        SendAsync<Report>(HttpMethod.Get, $"api/layout/{layoutId}/report");

    //---sends a request and reads the json answer
    private async Task<T> SendAsync<T>(HttpMethod method, string url, object? body = null, bool withKey = true)
    {
        using var response = await SendRawAsync(method, url, body, withKey);
        var result = await response.Content.ReadFromJsonAsync<T>();
        return result ?? throw new ApiException(response.StatusCode, "The API sent back an empty answer.");
    }

    //---one place that builds the request, adds the key, sends it and turns failures into ApiExceptions (DRY)
    private async Task<HttpResponseMessage> SendRawAsync(HttpMethod method, string url, object? body, bool withKey)
    {
        using var request = new HttpRequestMessage(method, url);

        if (withKey)
        {
            if (session.ApiKey == null)
                throw new ApiException(HttpStatusCode.Unauthorized, "Sign up first so the API knows who you are.");
            request.Headers.Add(ApiKeyHeader, session.ApiKey);
        }

        //-----JsonContent writes camelCase json, the same as the api reads
        //--ref https://learn.microsoft.com/en-us/dotnet/api/system.net.http.json.jsoncontent
        if (body != null)
            request.Content = JsonContent.Create(body);

        HttpResponseMessage response;
        try
        {
            response = await http.SendAsync(request);
        }
        catch (HttpRequestException)
        {
            throw new ApiException(HttpStatusCode.ServiceUnavailable, "Can't reach the FengShui API. Is it running?");
        }

        if (!response.IsSuccessStatusCode)
        {
            var message = await ReadErrorAsync(response);
            response.Dispose();
            throw new ApiException(response.StatusCode, message);
        }

        return response;
    }

    //--------the api sends short plain-text reasons for 400s, everything else gets a friendly line
    private static async Task<string> ReadErrorAsync(HttpResponseMessage response)
    {
        var text = (await response.Content.ReadAsStringAsync()).Trim();

        return response.StatusCode switch
        {
            HttpStatusCode.Unauthorized when text.Length > 0 && !text.StartsWith('{') => text,
            HttpStatusCode.Unauthorized => "You've been signed out. Sign in again.",
            HttpStatusCode.Conflict when text.Length > 0 => text,
            HttpStatusCode.Forbidden => "You're not allowed to do that.",
            HttpStatusCode.NotFound => text.Length > 0 && !text.StartsWith('{') ? text : "That doesn't exist any more.",
            HttpStatusCode.BadRequest when text.Length > 0 && !text.StartsWith('{') => text,
            HttpStatusCode.BadRequest => "Something in that wasn't valid.",
            _ => $"The API had a problem ({(int)response.StatusCode})."
        };
    }
}
