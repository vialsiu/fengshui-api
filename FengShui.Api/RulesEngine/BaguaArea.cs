//----the 9 life areas of the bagua
namespace FengShui.Api.RulesEngine;

/// <summary>
/// the 9 areas of the bagua map
/// </summary>
public enum BaguaArea
{
    /// <summary>wealth and abundance, far left</summary>
    Wealth,
    /// <summary>fame and reputation, far middle</summary>
    Fame,
    /// <summary>love and relationships, far right</summary>
    Love,
    /// <summary>family, middle left</summary>
    Family,
    /// <summary>health and balance, the centre</summary>
    Health,
    /// <summary>creativity and children, middle right</summary>
    Creativity,
    /// <summary>knowledge and self growth, near left</summary>
    Knowledge,
    /// <summary>career and life path, near middle</summary>
    Career,
    /// <summary>helpful people and travel, near right</summary>
    HelpfulPeople
}

/// <summary>
/// display names for the bagua areas
/// </summary>
public static class BaguaAreaLabels
{
    /// <summary>
    /// the area as words, like "helpful people"
    /// </summary>
    /// <param name="area">the area</param>
    /// <returns>its name in lowercase</returns>
    //------ref https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/switch-expression
    public static string Label(this BaguaArea area)
    {
        //---only helpful people needs a space, the rest are one word already
        return area switch
        {
            BaguaArea.HelpfulPeople => "helpful people",
            _ => area.ToString().ToLowerInvariant()
        };
    }
}