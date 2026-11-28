//--------turns the pieces a player sends into real placements, and checks they make sense
using FengShui.Api.DTOs;

namespace FengShui.Api.Services;

/// <summary>
/// checks and builds the pieces of a layout, used for saving, checking and qi flow
/// </summary>
public interface IPlacementService
{
    /// <summary>
    /// looks up the room and request, then checks every piece exists, fits, doesn't overlap and is owned
    /// </summary>
    /// <param name="roomId">the room</param>
    /// <param name="requestId">the request, or null for the player's own room</param>
    /// <param name="pieces">what was sent</param>
    /// <param name="playerId">who's asking, null for the admin</param>
    /// <param name="isAdmin">true for the admin key</param>
    /// <returns>the built pieces, or what's wrong</returns>
    Task<PlacementResult> BuildAsync(int roomId, int? requestId, IReadOnlyList<PlacementDTO> pieces,
        int? playerId, bool isAdmin);
}