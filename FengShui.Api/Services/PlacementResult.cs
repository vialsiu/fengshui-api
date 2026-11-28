//------what the placement service hands back, either everything built or what went wrong
using FengShui.Api.Models;

namespace FengShui.Api.Services;

/// <summary>
/// the room, request and built pieces for a layout, or the reason it isn't valid
/// </summary>
/// <param name="Room">the room the layout is in</param>
/// <param name="Request">the request it's for, null for your own room</param>
/// <param name="Placements">every piece with its furniture type set</param>
/// <param name="Error">what's wrong, null when it's fine</param>
/// <param name="NotFound">true when the problem is a room or request that doesn't exist</param>
//---a record is a class made for holding data, it writes the constructor and properties itself
//-----ref https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record
public record PlacementResult(Room? Room, Request? Request, List<Placement> Placements, string? Error, bool NotFound)
{
    /// <summary>true when there was no problem</summary>
    public bool Ok => Error == null;

    /// <summary>
    /// a result for something that went wrong
    /// </summary>
    /// <param name="error">what went wrong</param>
    /// <param name="notFound">true if a room or request doesn't exist</param>
    /// <returns>the failed result</returns>
    public static PlacementResult Fail(string error, bool notFound = false)
    {
        return new PlacementResult(null, null, new List<Placement>(), error, notFound);
    }
}