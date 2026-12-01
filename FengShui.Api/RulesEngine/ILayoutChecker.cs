//---the task service that judges a whole layout against every rule
using FengShui.Api.Models;

namespace FengShui.Api.RulesEngine;

/// <summary>
/// checks a layout against the feng shui rules and scores it
/// </summary>
public interface ILayoutChecker
{
    /// <summary>
    /// runs every rule for the room's kind and works out the harmony score
    /// </summary>
    /// <param name="room">the room</param>
    /// <param name="placements">every piece, with its furniture type set</param>
    /// <param name="request">the request with its inventory, null for your own room</param>
    /// <returns>the harmony and the broken and kept rules</returns>
    Task<LayoutCheckResult> CheckAsync(Room room, IReadOnlyList<Placement> placements, Request? request);
}