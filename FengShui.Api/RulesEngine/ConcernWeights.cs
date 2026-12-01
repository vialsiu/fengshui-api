//------which rules count double for each worry a client has
using FengShui.Api.Models;
using static FengShui.Api.RulesEngine.RuleCodes;

namespace FengShui.Api.RulesEngine;

/// <summary>
/// the rules that matter most for each client concern
/// </summary>
public static class ConcernWeights
{
    //---a client who can't sleep cares most about the bed, one who can't focus about the desk, and so on
    private static readonly Dictionary<Concern, HashSet<string>> Doubled = new()
    {
        [Concern.Sleep] = [Coffin, BedSeesDoor, BedSolidWall, BedUnderWindow, MirrorFacesBed],
        [Concern.Focus] = [DeskSeesDoor, DeskKnowledge, NoStuckCorners],
        [Concern.Family] = [SofaSolidWall, SofaSeesDoor, DoorClear],
        [Concern.Money] = [PlantWealth, QiReachesWindow, DoorClear]
    };

    /// <summary>
    /// 2 if this rule matters for the concern, otherwise 1
    /// </summary>
    /// <param name="concern">the client's concern, null for your own room</param>
    /// <param name="code">the rule code</param>
    /// <returns>the multiplier</returns>
    public static int Multiplier(Concern? concern, string code)
    {
        return concern is Concern c && Doubled[c].Contains(code) ? 2 : 1;
    }
}