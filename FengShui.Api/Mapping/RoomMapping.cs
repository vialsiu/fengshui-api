//-----rooms between the database and the api, the door and window become objects in the dto
using FengShui.Api.DTOs;
using FengShui.Api.Models;

namespace FengShui.Api.Mapping;

/// <summary>
/// model to dto and dto to model for rooms
/// </summary>
public static class RoomMapping
{
    /// <summary>
    /// the dto for a stored room
    /// </summary>
    /// <param name="room">the stored room</param>
    /// <param name="playerId">who's asking, so the dto can say if it's theirs</param>
    /// <returns>the dto</returns>
    public static RoomDTO ToDto(this Room room, int? playerId)
    {
        return new RoomDTO
        {
            Id = room.Id,
            Name = room.Name,
            Kind = room.Kind.ToText(),
            Cols = room.Cols,
            Rows = room.Rows,
            //---three flat columns in the database turn into one door object here
            Door = new OpeningDTO { Wall = room.DoorWall.ToText(), From = room.DoorFrom, To = room.DoorTo },
            Window = new OpeningDTO { Wall = room.WindowWall.ToText(), From = room.WindowFrom, To = room.WindowTo },
            NorthWall = room.NorthWall.ToText(),
            IsMine = room.PlayerId != null && room.PlayerId == playerId
        };
    }

    /// <summary>
    /// copies a new room onto the model, only call this after it's been validated
    /// </summary>
    /// <param name="dto">what was sent</param>
    /// <param name="target">the room to fill in</param>
    public static void CopyTo(this RoomCreateDTO dto, Room target)
    {
        EnumText.TryParse<RoomKind>(dto.Kind, out var kind);
        target.Kind = kind;
        CopyShape(target, dto.Name!, dto.Cols, dto.Rows, dto.Door!, dto.Window!, dto.NorthWall);
    }

    /// <summary>
    /// copies the changes onto an existing room, the kind stays the same, only call this after it's been validated
    /// </summary>
    /// <param name="dto">what was sent</param>
    /// <param name="target">the room to change</param>
    public static void CopyTo(this RoomUpdateDTO dto, Room target)
    {
        CopyShape(target, dto.Name!, dto.Cols, dto.Rows, dto.Door!, dto.Window!, dto.NorthWall);
    }

    //------both dtos share everything except the kind, so the shared part lives here once
    private static void CopyShape(Room target, string name, int cols, int rows,
        OpeningDTO door, OpeningDTO window, string? northWall)
    {
        target.Name = name.Trim();
        target.Cols = cols;
        target.Rows = rows;

        EnumText.TryParse<Wall>(door.Wall, out var doorWall);
        target.DoorWall = doorWall;
        target.DoorFrom = door.From;
        target.DoorTo = door.To;

        EnumText.TryParse<Wall>(window.Wall, out var windowWall);
        target.WindowWall = windowWall;
        target.WindowFrom = window.From;
        target.WindowTo = window.To;

        EnumText.TryParse<Wall>(northWall, out var north);
        target.NorthWall = north;
    }
}