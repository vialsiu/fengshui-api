//---the checker's result to the dto the api sends back
using FengShui.Api.DTOs;
using FengShui.Api.RulesEngine;

namespace FengShui.Api.Mapping;

/// <summary>
/// layout check result to dto
/// </summary>
public static class CheckMapping
{
    /// <summary>
    /// the dto for a whole check
    /// </summary>
    /// <param name="result">what the checker found</param>
    /// <returns>the dto</returns>
    public static CheckResultDTO ToDto(this LayoutCheckResult result)
    {
        return new CheckResultDTO
        {
            Harmony = result.Harmony,
            Broken = result.Broken.Select(ToDto).ToList(),
            Kept = result.Kept.Select(ToDto).ToList()
        };
    }

    /// <summary>
    /// the dto for one rule's verdict
    /// </summary>
    /// <param name="verdict">the rule and how it came out</param>
    /// <returns>the dto</returns>
    public static RuleResultDTO ToDto(this RuleVerdict verdict)
    {
        return new RuleResultDTO
        {
            Code = verdict.Rule.Code,
            Title = verdict.Rule.Title,
            Why = verdict.Rule.Why,
            Weight = verdict.Weight,
            Pieces = verdict.Pieces.ToList()
        };
    }
}