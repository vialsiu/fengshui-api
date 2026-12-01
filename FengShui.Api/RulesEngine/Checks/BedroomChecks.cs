//---the five bedroom rules, each one a small class
using FengShui.Api.Models;

namespace FengShui.Api.RulesEngine.Checks;

/// <summary>
/// feet pointing straight at the door, the coffin position
/// </summary>
public class CoffinCheck : RuleCheck
{
    /// <inheritdoc />
    public override string Code => RuleCodes.Coffin;

    /// <inheritdoc />
    public override RuleOutcome Check(RuleContext context)
    {
        var beds = Placed(context, BedCodes);
        if (beds.Count == 0)
            return WhenMissing(context, BedCodes);

        var room = context.Room;
        //------the feet point at the door wall and the bed lines up with the doorway
        var broken = beds
            .Where(b => WallTowards(Front(b.Rotation)) == room.DoorWall
                        && LinesUpWith(b, room.DoorWall, room.DoorFrom, room.DoorTo))
            .Select(b => b.FurnitureType.Code)
            .ToArray();

        return broken.Length > 0 ? RuleOutcome.Broken(broken) : RuleOutcome.Kept;
    }
}

/// <summary>
/// the command position, lying in bed you can see the door
/// </summary>
public class BedSeesDoorCheck : RuleCheck
{
    /// <inheritdoc />
    public override string Code => RuleCodes.BedSeesDoor;

    /// <inheritdoc />
    public override RuleOutcome Check(RuleContext context)
    {
        var beds = Placed(context, BedCodes);
        if (beds.Count == 0)
            return WhenMissing(context, BedCodes);

        var broken = beds
            .Where(b => !SeesDoor(context.Room, b))
            .Select(b => b.FurnitureType.Code)
            .ToArray();

        return broken.Length > 0 ? RuleOutcome.Broken(broken) : RuleOutcome.Kept;
    }
}

/// <summary>
/// the headboard is against a solid wall, no window or door behind it
/// </summary>
public class BedSolidWallCheck : RuleCheck
{
    /// <inheritdoc />
    public override string Code => RuleCodes.BedSolidWall;

    /// <inheritdoc />
    public override RuleOutcome Check(RuleContext context)
    {
        var beds = Placed(context, BedCodes);
        if (beds.Count == 0)
            return WhenMissing(context, BedCodes);

        var room = context.Room;
        var broken = beds.Where(b =>
        {
            var back = BackWall(b);

            //----floating in the room, or an opening right behind the headboard, both count as not solid
            var againstWall = Touches(room, b, back);
            var windowBehind = room.WindowWall == back && LinesUpWith(b, back, room.WindowFrom, room.WindowTo);
            var doorBehind = room.DoorWall == back && LinesUpWith(b, back, room.DoorFrom, room.DoorTo);
            return !againstWall || windowBehind || doorBehind;
        })
        .Select(b => b.FurnitureType.Code)
        .ToArray();

        return broken.Length > 0 ? RuleOutcome.Broken(broken) : RuleOutcome.Kept;
    }
}

/// <summary>
/// no bed pushed up under the window
/// </summary>
public class BedUnderWindowCheck : RuleCheck
{
    /// <inheritdoc />
    public override string Code => RuleCodes.BedUnderWindow;

    /// <inheritdoc />
    public override RuleOutcome Check(RuleContext context)
    {
        var beds = Placed(context, BedCodes);
        if (beds.Count == 0)
            return WhenMissing(context, BedCodes);

        var room = context.Room;
        //-------any side of the bed against the window wall, lined up with the window
        var broken = beds
            .Where(b => Touches(room, b, room.WindowWall)
                        && LinesUpWith(b, room.WindowWall, room.WindowFrom, room.WindowTo))
            .Select(b => b.FurnitureType.Code)
            .ToArray();

        return broken.Length > 0 ? RuleOutcome.Broken(broken) : RuleOutcome.Kept;
    }
}

/// <summary>
/// no mirror lined up with the bed across the room
/// </summary>
public class MirrorFacesBedCheck : RuleCheck
{
    /// <inheritdoc />
    public override string Code => RuleCodes.MirrorFacesBed;

    /// <inheritdoc />
    public override RuleOutcome Check(RuleContext context)
    {
        var beds = Placed(context, BedCodes);
        if (beds.Count == 0)
            return RuleOutcome.NotApplicable;

        //---no mirror at all means the rule is kept
        var mirrors = Placed(context, "mirror");
        if (mirrors.Count == 0)
            return RuleOutcome.Kept;

        var facing = mirrors.Any(m =>
        {
            //------a mirror reflects out of its long sides, so it faces whatever is in line across from them
            var (width, height) = Geometry.Size(m.FurnitureType, m.Rotation);
            var acrossWall = width >= height ? Wall.Top : Wall.Left;
            var (start, length) = width >= height ? (m.Col, width) : (m.Row, height);
            return beds.Any(b => LinesUpWith(b, acrossWall, start, start + length));
        });

        return facing ? RuleOutcome.Broken("mirror") : RuleOutcome.Kept;
    }
}