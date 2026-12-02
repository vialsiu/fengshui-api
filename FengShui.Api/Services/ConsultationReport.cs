//---everything that goes into a consultation report, before it becomes a dto
using FengShui.Api.Models;
using FengShui.Api.RulesEngine;

namespace FengShui.Api.Services;

/// <summary>
/// a before and after for one saved layout
/// </summary>
/// <param name="Layout">the saved layout, with its room loaded</param>
/// <param name="Request">the request it's for, with the client, null for your own room</param>
/// <param name="StartHarmony">harmony of the client's messy starting layout</param>
/// <param name="Now">the check of the saved layout</param>
/// <param name="Fixed">rules that were broken at the start and are kept now</param>
//------ref https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record
public record ConsultationReport(
    Layout Layout,
    Request? Request,
    int StartHarmony,
    LayoutCheckResult Now,
    IReadOnlyList<RuleVerdict> Fixed);