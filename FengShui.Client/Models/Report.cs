namespace FengShui.Client.Models;

/// <summary>
/// the before and after of a consultation
/// </summary>
public class Report
{
    /// <summary>the saved layout</summary>
    public int LayoutId { get; set; }
    /// <summary>the request it was for</summary>
    public int? RequestId { get; set; }
    /// <summary>the client</summary>
    public string? ClientName { get; set; }
    /// <summary>their concern</summary>
    public string? Concern { get; set; }
    /// <summary>the room</summary>
    public string? RoomName { get; set; }
    /// <summary>harmony before you started</summary>
    public int StartHarmony { get; set; }
    /// <summary>harmony now</summary>
    public int Harmony { get; set; }
    /// <summary>rules you fixed</summary>
    public List<RuleResult> Fixed { get; set; } = new List<RuleResult>();
    /// <summary>rules still broken</summary>
    public List<RuleResult> StillBroken { get; set; } = new List<RuleResult>();
}
