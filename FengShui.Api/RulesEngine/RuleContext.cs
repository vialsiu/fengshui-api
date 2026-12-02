//---everything a rule needs to look at, put together once per check
using FengShui.Api.Models;

namespace FengShui.Api.RulesEngine;

/// <summary>
/// the room, the pieces, the request and the qi flow for one check
/// </summary>
/// <param name="Room">the room being checked</param>
/// <param name="Placements">every piece, with its furniture type set</param>
/// <param name="Request">the request it's for, with the inventory loaded, null for your own room</param>
/// <param name="QiFlow">the qi flow, worked out once and shared by the rules that need it</param>
//-----ref https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record
public record RuleContext(Room Room, IReadOnlyList<Placement> Placements, Request? Request, QiFlowResult QiFlow);