//--------runs every rule check and turns the results into a harmony score
using FengShui.Api.Models;
using FengShui.Api.Repositories;

namespace FengShui.Api.RulesEngine;

/// <summary>
/// the rules engine, it runs every check without knowing what any of them do
/// </summary>
/// <param name="rules">the rules' wording, so a rule the admin deleted stops counting</param>
/// <param name="checks">every rule check, handed in by dependency injection</param>
//------ref https://refactoring.guru/design-patterns/strategy
public class LayoutChecker(IRuleRepository rules, IEnumerable<IRuleCheck> checks) : ILayoutChecker
{
    /// <inheritdoc />
    public async Task<LayoutCheckResult> CheckAsync(Room room, IReadOnlyList<Placement> placements, Request? request)
    {
        //-------qi flow is the slow part, so it's worked out once here and shared by every rule
        var context = new RuleContext(room, placements, request, QiFlow.Trace(room, placements));
        var checksByCode = checks.ToDictionary(c => c.Code);

        var broken = new List<RuleVerdict>();
        var kept = new List<RuleVerdict>();

        //------only the rules for this kind of room, plus the any-room ones
        foreach (var rule in await rules.GetForRoomKindAsync(room.Kind))
        {
            if (!checksByCode.TryGetValue(rule.Code, out var check))
                continue;

            var outcome = check.Check(context);
            if (!outcome.Applies)
                continue;

            //--a tip is worth 1, a suggestion 3, and double that if it matters for the client's concern
            var weight = (int)rule.Severity * ConcernWeights.Multiplier(request?.Concern, rule.Code);
            var verdict = new RuleVerdict(rule, weight, outcome.Pieces);
            if (outcome.IsBroken)
                broken.Add(verdict);
            else
                kept.Add(verdict);
        }

        var keptWeight = kept.Sum(v => v.Weight);
        var total = keptWeight + broken.Sum(v => v.Weight);

        //-------nothing to judge counts as perfect harmony, otherwise it's the share of the weight that was kept
        var harmony = total == 0 ? 100 : (int)Math.Round(100.0 * keptWeight / total);

        return new LayoutCheckResult(harmony, broken.OrderByDescending(v => v.Weight).ToList(), kept);
    }
}