namespace FengShui.Client.Models;

/// <summary>
/// what the rules engine thought of a layout
/// </summary>
public class CheckResult
{
    /// <summary>0 to 100</summary>
    public int Harmony { get; set; }
    /// <summary>rules that are broken, heaviest first</summary>
    public List<RuleResult> Broken { get; set; } = new List<RuleResult>();
    /// <summary>rules that are kept</summary>
    public List<RuleResult> Kept { get; set; } = new List<RuleResult>();
}

/// <summary>
/// how one rule came out
/// </summary>
public class RuleResult
{
    /// <summary>the rule's code</summary>
    public string? Code { get; set; }
    /// <summary>the rule in a few words</summary>
    public string? Title { get; set; }
    /// <summary>why it matters</summary>
    public string? Why { get; set; }
    /// <summary>how much it counts towards harmony</summary>
    public int Weight { get; set; }
    /// <summary>the furniture codes involved</summary>
    public List<string> Pieces { get; set; } = new List<string>();
}
