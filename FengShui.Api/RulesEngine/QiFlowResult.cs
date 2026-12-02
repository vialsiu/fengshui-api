//---what the qi flow search finds
namespace FengShui.Api.RulesEngine;

/// <summary>
/// how qi moves through a room
/// </summary>
/// <param name="Path">squares from the door to the nearest window square, in order, empty if it never gets there</param>
/// <param name="Stuck">open squares qi never reaches</param>
/// <param name="ReachesWindow">false if furniture blocks every way to the window</param>
//-------ref https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record
public record QiFlowResult(
    IReadOnlyList<(int Col, int Row)> Path,
    IReadOnlyList<(int Col, int Row)> Stuck,
    bool ReachesWindow);