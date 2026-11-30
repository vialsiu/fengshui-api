//----the two living room rules
namespace FengShui.Api.RulesEngine.Checks;

/// <summary>
/// the sofa's back is against a wall, not floating in the middle of the room
/// </summary>
public class SofaSolidWallCheck : RuleCheck
{
    /// <inheritdoc />
    public override string Code => RuleCodes.SofaSolidWall;

    /// <inheritdoc />
    public override RuleOutcome Check(RuleContext context)
    {
        var sofas = Placed(context, "sofa");
        if (sofas.Count == 0)
            return WhenMissing(context, "sofa");

        return sofas.All(s => Touches(context.Room, s, BackWall(s))) ? RuleOutcome.Kept : RuleOutcome.Broken("sofa");
    }
}

/// <summary>
/// sitting on the sofa you can see the door
/// </summary>
public class SofaSeesDoorCheck : RuleCheck
{
    /// <inheritdoc />
    public override string Code => RuleCodes.SofaSeesDoor;

    /// <inheritdoc />
    public override RuleOutcome Check(RuleContext context)
    {
        var sofas = Placed(context, "sofa");
        if (sofas.Count == 0)
            return WhenMissing(context, "sofa");

        return sofas.All(s => SeesDoor(context.Room, s)) ? RuleOutcome.Kept : RuleOutcome.Broken("sofa");
    }
}