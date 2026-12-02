//-----what checking a whole layout gives back
using FengShui.Api.Models;

namespace FengShui.Api.RulesEngine;

/// <summary>
/// how one rule came out, with its wording from the database
/// </summary>
/// <param name="Rule">the rule's wording</param>
/// <param name="Weight">how much it counts towards harmony</param>
/// <param name="Pieces">the furniture codes that break it</param>
//----ref https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record
public record RuleVerdict(Rule Rule, int Weight, IReadOnlyList<string> Pieces);

/// <summary>
/// the harmony score and every rule, broken or kept
/// </summary>
/// <param name="Harmony">0 to 100</param>
/// <param name="Broken">rules the layout breaks, heaviest first</param>
/// <param name="Kept">rules the layout follows</param>
public record LayoutCheckResult(int Harmony, IReadOnlyList<RuleVerdict> Broken, IReadOnlyList<RuleVerdict> Kept);