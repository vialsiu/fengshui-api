//--------checks a room's size and that the door and window actually fit on their walls
using FengShui.Api.DTOs;
using FengShui.Api.Mapping;
using FengShui.Api.Models;

namespace FengShui.Api.Validation;

/// <summary>
/// rules for a valid room, sizes are in half-squares (25cm)
/// </summary>
public static class RoomValidator
{
    /// <summary>smallest side, 8 is 2 metres</summary>
    public const int MinSize = 8;
    /// <summary>biggest side, 28 is 7 metres</summary>
    public const int MaxSize = 28;
    /// <summary>narrowest door, 3 is 75cm</summary>
    public const int MinDoorWidth = 3;
    /// <summary>narrowest window</summary>
    public const int MinWindowWidth = 2;
    /// <summary>longest room name</summary>
    public const int MaxNameLength = 40;

    /// <summary>
    /// checks a new room, including its kind
    /// </summary>
    /// <param name="dto">the room</param>
    /// <returns>what's wrong, or null if it's fine</returns>
    public static string? Validate(RoomCreateDTO dto)
    {
        if (!EnumText.TryParse<RoomKind>(dto.Kind, out _))
            return $"the kind has to be one of: {EnumText.Options<RoomKind>()}";

        return ValidateShape(dto.Name, dto.Cols, dto.Rows, dto.Door, dto.Window, dto.NorthWall);
    }

    //---same method name, different parameter, c# picks the right one (overloading)
    /// <summary>
    /// checks the changes to a room, the kind can't change so it isn't checked
    /// </summary>
    /// <param name="dto">the changes</param>
    /// <returns>what's wrong, or null if it's fine</returns>
    public static string? Validate(RoomUpdateDTO dto)
    {
        return ValidateShape(dto.Name, dto.Cols, dto.Rows, dto.Door, dto.Window, dto.NorthWall);
    }

    private static string? ValidateShape(string? name, int cols, int rows,
        OpeningDTO? door, OpeningDTO? window, string? northWall)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "the room needs a name";
        if (name.Trim().Length > MaxNameLength)
            return $"the name can be at most {MaxNameLength} characters";

        if (cols < MinSize || cols > MaxSize || rows < MinSize || rows > MaxSize)
            return $"each side has to be between {MinSize} and {MaxSize} half-squares (2 to 7 metres)";

        var doorError = CheckOpening("door", door, cols, rows, MinDoorWidth);
        if (doorError != null)
            return doorError;

        var windowError = CheckOpening("window", window, cols, rows, MinWindowWidth);
        if (windowError != null)
            return windowError;

        if (!EnumText.TryParse<Wall>(northWall, out _))
            return $"the north wall has to be one of: {EnumText.Options<Wall>()}";

        //-----a door and a window can share a wall, just not the same stretch of it
        if (door!.Wall!.Trim().Equals(window!.Wall!.Trim(), StringComparison.OrdinalIgnoreCase)
            && door.From < window.To && window.From < door.To)
            return $"the door and the window overlap on the {door.Wall.Trim().ToLowerInvariant()} wall";

        return null;
    }

    //------from and to count half-squares along the wall starting at 1, and to isn't included
    private static string? CheckOpening(string what, OpeningDTO? opening, int cols, int rows, int minWidth)
    {
        if (opening == null)
            return $"the room needs a {what}";

        if (!EnumText.TryParse<Wall>(opening.Wall, out var wall))
            return $"the {what} wall has to be one of: {EnumText.Options<Wall>()}";

        //---top and bottom walls run along the columns, left and right along the rows
        //--ref https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/patterns
        var length = wall is Wall.Top or Wall.Bottom ? cols : rows;

        if (opening.From < 1 || opening.To > length + 1 || opening.To <= opening.From)
            return $"the {what} has to fit on the {wall.ToText()} wall: from 1, up to {length + 1}, and to after from";

        if (opening.To - opening.From < minWidth)
            return $"the {what} has to be at least {minWidth} half-squares wide";

        return null;
    }
}