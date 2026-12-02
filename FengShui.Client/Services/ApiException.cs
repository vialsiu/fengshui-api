using System.Net;

namespace FengShui.Client.Services;

/// <summary>
/// thrown when the api says no, the message is already readable so pages can just show it
/// </summary>
//---ref https://learn.microsoft.com/en-us/dotnet/standard/exceptions/how-to-create-user-defined-exceptions
public class ApiException : Exception
{
    /// <summary>the http status the api answered with</summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>
    /// makes the exception with the status code and a message for the player
    /// </summary>
    public ApiException(HttpStatusCode statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}
