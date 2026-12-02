//------the study rule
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