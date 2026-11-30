//------the two study rules
namespace FengShui.Api.RulesEngine.Checks;

/// <summary>
/// sitting at the desk you can see the door, not with your back to it
/// </summary>
public class DeskSeesDoorCheck : RuleCheck
{
    /// <inheritdoc />
    public override string Code => RuleCodes.DeskSeesDoor;

    /// <inheritdoc />
    public override RuleOutcome Check(RuleContext context)
    {
        var desks = Placed(context, "desk");
        if (desks.Count == 0)
            return WhenMissing(context, "desk");

        return desks.All(d => SeesDoor(context.Room, d)) ? RuleOutcome.Kept : RuleOutcome.Broken("desk");
    }
}

/// <summary>
/// the desk sits in the knowledge area of the bagua
/// </summary>
public class DeskKnowledgeCheck : RuleCheck
{
    /// <inheritdoc />
    public override string Code => RuleCodes.DeskKnowledge;

    /// <inheritdoc />
    public override RuleOutcome Check(RuleContext context)
    {
        var desks = Placed(context, "desk");
        if (desks.Count == 0)
            return WhenMissing(context, "desk");

        //---one desk in the knowledge area is enough, judged by its middle square
        var inKnowledge = desks.Any(d =>
        {
            var (col, row) = CentreSquare(d);
            return BaguaMap.AreaAt(context.Room, col, row) == BaguaArea.Knowledge;
        });

        return inKnowledge ? RuleOutcome.Kept : RuleOutcome.Broken("desk");
    }
}