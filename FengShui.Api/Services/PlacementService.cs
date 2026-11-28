//---the one place that decides if a set of pieces is a valid layout
using FengShui.Api.DTOs;
using FengShui.Api.Models;
using FengShui.Api.Repositories;
using FengShui.Api.RulesEngine;

namespace FengShui.Api.Services;

/// <summary>
/// builds and checks the pieces of a layout
/// </summary>
/// <param name="rooms">where rooms are stored</param>
/// <param name="requests">where requests and their inventories are stored</param>
/// <param name="furniture">where furniture types are stored</param>
public class PlacementService(
    IRoomRepository rooms,
    IRequestRepository requests,
    IFurnitureTypeRepository furniture) : IPlacementService
{
    /// <summary>most pieces one layout can have</summary>
    public const int MaxPieces = 60;

    /// <inheritdoc />
    public async Task<PlacementResult> BuildAsync(int roomId, int? requestId, IReadOnlyList<PlacementDTO> pieces,
        int? playerId, bool isAdmin)
    {
        //------a request decides the room, without one it has to be the player's own room
        Request? request = null;
        Room? room;
        if (requestId is int id)
        {
            request = await requests.GetWithDetailsAsync(id);
            if (request == null)
                return PlacementResult.Fail($"there's no request with the id {id}", notFound: true);
            if (request.RoomId != roomId)
                return PlacementResult.Fail("that request is for a different room");
            room = request.Room;
        }
        else
        {
            room = await rooms.GetByIdAsync(roomId);
            if (room == null)
                return PlacementResult.Fail($"there's no room with the id {roomId}", notFound: true);
            if (!isAdmin && room.PlayerId != playerId)
                return PlacementResult.Fail("without a request you can only use one of your own rooms");
        }

        if (pieces.Count > MaxPieces)
            return PlacementResult.Fail($"a layout can have at most {MaxPieces} pieces");

        //----every code looked up in one trip to the database
        if (pieces.Any(p => string.IsNullOrWhiteSpace(p.Furniture)))
            return PlacementResult.Fail("every piece needs a furniture code");
        var codes = pieces.Select(p => p.Furniture!.Trim()).ToList();
        var types = await furniture.GetByCodesAsync(codes);
        var missing = codes.Where(c => !types.ContainsKey(c)).Distinct().ToList();
        if (missing.Count > 0)
            return PlacementResult.Fail($"there's no furniture with the code: {string.Join(", ", missing)}");

        var placements = new List<Placement>();
        foreach (var piece in pieces)
        {
            if (!Geometry.Rotations.Contains(piece.Rotation))
                return PlacementResult.Fail("rotation has to be 0, 90, 180 or 270");

            var type = types[piece.Furniture!.Trim()];
            var placement = new Placement
            {
                FurnitureTypeId = type.Id,
                FurnitureType = type,
                Col = piece.Col,
                Row = piece.Row,
                Rotation = piece.Rotation
            };

            if (!Geometry.FitsIn(placement, room))
                return PlacementResult.Fail($"the {type.Code} at col {piece.Col}, row {piece.Row} sticks out of the room");

            placements.Add(placement);
        }

        var overlap = FindOverlap(placements);
        if (overlap != null)
            return PlacementResult.Fail(overlap);

        if (request != null)
        {
            var notOwned = CheckOwned(placements, request);
            if (notOwned != null)
                return PlacementResult.Fail(notOwned);
        }

        return new PlacementResult(room, request, placements, null, false);
    }

    //---------each solid piece claims its squares, a square claimed twice is an overlap, rugs can go under anything
    private static string? FindOverlap(List<Placement> placements)
    {
        var taken = new Dictionary<(int Col, int Row), string>();
        foreach (var placement in placements.Where(p => !p.FurnitureType.IsFlat))
        {
            foreach (var cell in Geometry.Cells(placement))
            {
                if (taken.TryGetValue(cell, out var other))
                    return $"the {placement.FurnitureType.Code} and the {other} overlap at col {cell.Col}, row {cell.Row}";
                taken[cell] = placement.FurnitureType.Code;
            }
        }
        return null;
    }

    //-----the client's inventory is the limit, you can't place a third nightstand if they own two
    private static string? CheckOwned(List<Placement> placements, Request request)
    {
        var owned = (request.Inventory ?? new List<InventoryItem>())
            .ToDictionary(i => i.FurnitureType.Code, i => i.Owned);
        var clientName = request.Client?.Name ?? "the client";

        foreach (var group in placements.GroupBy(p => p.FurnitureType.Code))
        {
            if (!owned.TryGetValue(group.Key, out var count))
                return $"{clientName} doesn't own a {group.Key}";
            if (group.Count() > count)
                return $"{clientName} only owns {count} {group.Key}, but the layout has {group.Count()}";
        }
        return null;
    }
}