//-----the base every rule inherits, the shared geometry lives here once instead of in every rule
using FengShui.Api.Models;

namespace FengShui.Api.RulesEngine;

/// <summary>
/// helpers for rule checks: which way pieces face, the door, the walls
/// </summary>
public abstract class RuleCheck : IRuleCheck
{
    /// <inheritdoc />
    public abstract string Code { get; }

    /// <inheritdoc />
    public abstract RuleOutcome Check(RuleContext context);

    /// <summary>both kinds of bed</summary>
    protected static readonly string[] BedCodes = ["bed", "single_bed"];

    /// <summary>
    /// every placed piece with one of these codes
    /// </summary>
    /// <param name="context">the check</param>
    /// <param name="codes">furniture codes</param>
    /// <returns>the matching pieces</returns>
    protected static List<Placement> Placed(RuleContext context, params string[] codes)
    {
        return context.Placements.Where(p => codes.Contains(p.FurnitureType.Code)).ToList();
    }

    /// <summary>
    /// what to say when a piece the rule is about isn't in the room at all
    /// </summary>
    /// <param name="context">the check</param>
    /// <param name="codes">the furniture codes the rule is about</param>
    /// <returns>broken if the client owns one and it's not placed, otherwise not applicable</returns>
    protected static RuleOutcome WhenMissing(RuleContext context, params string[] codes)
    {
        //---if the client owns a desk it should be in the room, if they don't own one the rule can't be judged
        var owned = context.Request?.Inventory?
            .Where(i => codes.Contains(i.FurnitureType.Code))
            .Select(i => i.FurnitureType.Code)
            .ToArray() ?? [];
        return owned.Length > 0 ? RuleOutcome.Broken(owned) : RuleOutcome.NotApplicable;
    }

    /// <summary>
    /// the way a piece faces, at rotation 0 everything faces down the grid
    /// </summary>
    /// <param name="rotation">0, 90, 180 or 270</param>
    /// <returns>one step in that direction, as a column and row change</returns>
    protected static (int Col, int Row) Front(int rotation)
    {
        //------each quarter turn clockwise: down, left, up, right
        return rotation switch
        {
            90 => (-1, 0),
            180 => (0, -1),
            270 => (1, 0),
            _ => (0, 1)
        };
    }

    /// <summary>
    /// the wall a direction points at
    /// </summary>
    /// <param name="direction">a step from Front</param>
    /// <returns>the wall it heads towards</returns>
    protected static Wall WallTowards((int Col, int Row) direction)
    {
        return direction switch
        {
            (0, 1) => Wall.Bottom,
            (0, -1) => Wall.Top,
            (-1, 0) => Wall.Left,
            _ => Wall.Right
        };
    }

    /// <summary>
    /// the wall behind a piece, where its back or headboard is
    /// </summary>
    /// <param name="placement">the piece</param>
    /// <returns>the wall behind it</returns>
    protected static Wall BackWall(Placement placement)
    {
        var (col, row) = Front(placement.Rotation);
        return WallTowards((-col, -row));
    }

    /// <summary>
    /// the exact middle of a piece, can be halfway between squares
    /// </summary>
    /// <param name="placement">the piece</param>
    /// <returns>its centre</returns>
    protected static (double Col, double Row) Centre(Placement placement)
    {
        var (width, height) = Geometry.Size(placement.FurnitureType, placement.Rotation);
        return (placement.Col + (width - 1) / 2.0, placement.Row + (height - 1) / 2.0);
    }

    /// <summary>
    /// the square in the middle of a piece, used to say which bagua area it's in
    /// </summary>
    /// <param name="placement">the piece</param>
    /// <returns>the middle square</returns>
    protected static (int Col, int Row) CentreSquare(Placement placement)
    {
        var (width, height) = Geometry.Size(placement.FurnitureType, placement.Rotation);
        return (placement.Col + (width - 1) / 2, placement.Row + (height - 1) / 2);
    }

    /// <summary>
    /// true if the door is somewhere in front of the piece, so whoever's using it can see who comes in
    /// </summary>
    /// <param name="room">the room</param>
    /// <param name="placement">the piece</param>
    /// <returns>whether the door is in front</returns>
    protected static bool SeesDoor(Room room, Placement placement)
    {
        var centre = Centre(placement);
        var door = DoorCentre(room);
        var front = Front(placement.Rotation);

        //---a dot product above 0 means the door is on the front side of the piece, not behind it
        //--------ref https://www.mathsisfun.com/algebra/vectors-dot-product.html
        var dot = front.Col * (door.Col - centre.Col) + front.Row * (door.Row - centre.Row);
        return dot > 0;
    }

    /// <summary>
    /// true if the side of a piece facing a wall is right up against it
    /// </summary>
    /// <param name="room">the room</param>
    /// <param name="placement">the piece</param>
    /// <param name="wall">the wall</param>
    /// <returns>whether it touches</returns>
    protected static bool Touches(Room room, Placement placement, Wall wall)
    {
        var (width, height) = Geometry.Size(placement.FurnitureType, placement.Rotation);
        return wall switch
        {
            Wall.Top => placement.Row == 1,
            Wall.Bottom => placement.Row + height - 1 == room.Rows,
            Wall.Left => placement.Col == 1,
            _ => placement.Col + width - 1 == room.Cols
        };
    }

    /// <summary>
    /// true if a piece lines up with part of a door or window along a wall
    /// </summary>
    /// <param name="placement">the piece</param>
    /// <param name="wall">the wall to measure along</param>
    /// <param name="from">where the opening starts</param>
    /// <param name="to">where it stops, not included</param>
    /// <returns>whether they line up</returns>
    protected static bool LinesUpWith(Placement placement, Wall wall, int from, int to)
    {
        var (width, height) = Geometry.Size(placement.FurnitureType, placement.Rotation);

        //-----top and bottom walls run along the columns, left and right along the rows
        var (start, length) = wall is Wall.Top or Wall.Bottom ? (placement.Col, width) : (placement.Row, height);
        return start < to && start + length > from;
    }

    //------the door's middle, just inside the room
    private static (double Col, double Row) DoorCentre(Room room)
    {
        var along = (room.DoorFrom + room.DoorTo - 1) / 2.0;
        return room.DoorWall switch
        {
            Wall.Top => (along, 1),
            Wall.Bottom => (along, room.Rows),
            Wall.Left => (1, along),
            _ => (room.Cols, along)
        };
    }
}