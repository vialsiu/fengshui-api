//------the study rule
namespace FengShui.Api.RulesEngine.Checks;

/// <summary>
/// sitting at the desk you can see the door, judged by the chair because that's where the person is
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

        //------the chair is where you sit, so it's the chair that has to face the door
        var chairs = Placed(context, "chair");
        if (chairs.Count > 0)
            return chairs.All(c => SeesDoor(context.Room, c)) ? RuleOutcome.Kept : RuleOutcome.Broken("chair");

        //---no chair placed yet, so the desk's own direction is the best guess
        return desks.All(d => SeesDoor(context.Room, d)) ? RuleOutcome.Kept : RuleOutcome.Broken("desk");
    }
}