//--------the three rules that count in every room, all about how qi moves
using FengShui.Api.Models;

namespace FengShui.Api.RulesEngine.Checks;

/// <summary>
/// nothing solid in the space the door swings through
/// </summary>
public class DoorClearCheck : RuleCheck
{
    /// <inheritdoc />
    public override string Code => RuleCodes.DoorClear;

    /// <inheritdoc />
    public override RuleOutcome Check(RuleContext context)
    {
        var room = context.Room;

        //---a door swings as far into the room as it is wide, so that whole patch has to stay clear
        var depth = room.DoorTo - room.DoorFrom;
        var swing = new HashSet<(int Col, int Row)>();
        for (var along = room.DoorFrom; along < room.DoorTo; along++)
        {
            for (var step = 0; step < depth; step++)
            {
                swing.Add(room.DoorWall switch
                {
                    Wall.Top => (along, 1 + step),
                    Wall.Bottom => (along, room.Rows - step),
                    Wall.Left => (1 + step, along),
                    _ => (room.Cols - step, along)
                });
            }
        }

        //------rugs lie flat so the door goes over them
        var blocking = context.Placements
            .Where(p => !p.FurnitureType.IsFlat && Geometry.Cells(p).Any(swing.Contains))
            .Select(p => p.FurnitureType.Code)
            .ToArray();

        return blocking.Length > 0 ? RuleOutcome.Broken(blocking) : RuleOutcome.Kept;
    }
}

/// <summary>
/// qi can get from the door all the way to the window
/// </summary>
public class QiReachesWindowCheck : RuleCheck
{
    /// <inheritdoc />
    public override string Code => RuleCodes.QiReachesWindow;

    /// <inheritdoc />
    public override RuleOutcome Check(RuleContext context)
    {
        //----the qi flow was already worked out once for the whole check, this just reads it
        return context.QiFlow.ReachesWindow ? RuleOutcome.Kept : RuleOutcome.Broken();
    }
}

/// <summary>
/// no open floor that qi never reaches
/// </summary>
public class NoStuckCornersCheck : RuleCheck
{
    /// <inheritdoc />
    public override string Code => RuleCodes.NoStuckCorners;

    /// <inheritdoc />
    public override RuleOutcome Check(RuleContext context)
    {
        return context.QiFlow.Stuck.Count == 0 ? RuleOutcome.Kept : RuleOutcome.Broken();
    }
}
