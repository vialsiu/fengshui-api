//--------one feng shui rule written as code, every rule class has this same shape
namespace FengShui.Api.RulesEngine;

/// <summary>
/// a check for one rule code, the engine runs every one of these without knowing what they do
/// </summary>
//----ref https://refactoring.guru/design-patterns/strategy
public interface IRuleCheck
{
    /// <summary>the rule code this checks, one of RuleCodes</summary>
    string Code { get; }

    /// <summary>
    /// judges a layout against this one rule
    /// </summary>
    /// <param name="context">the room, pieces, request and qi flow</param>
    /// <returns>kept, broken or not applicable</returns>
    RuleOutcome Check(RuleContext context);
}