//------how one rule came out: kept, broken, or it doesn't apply to this room
namespace FengShui.Api.RulesEngine;

/// <summary>
/// the result of one rule check
/// </summary>
/// <param name="Applies">false when the rule can't be judged, like a mirror rule with no bed</param>
/// <param name="IsBroken">true when the layout breaks the rule</param>
/// <param name="Pieces">furniture codes that break it, can be empty for whole-room rules</param>
//---ref https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record
public record RuleOutcome(bool Applies, bool IsBroken, IReadOnlyList<string> Pieces)
{
    /// <summary>the rule doesn't count for this layout</summary>
    public static readonly RuleOutcome NotApplicable = new(false, false, []);

    /// <summary>the layout follows the rule</summary>
    public static readonly RuleOutcome Kept = new(true, false, []);

    /// <summary>
    /// the layout breaks the rule
    /// </summary>
    /// <param name="pieces">the furniture codes to blame, if any</param>
    /// <returns>a broken outcome</returns>
    //--params lets you pass any number of codes, or none, without making a list first
    //---ref https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/method-parameters#params-modifier
    public static RuleOutcome Broken(params string[] pieces)
    {
        return new RuleOutcome(true, true, pieces.Distinct().ToList());
    }
}