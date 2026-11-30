//-----qi flow result to the dto the api sends back
using FengShui.Api.DTOs;
using FengShui.Api.RulesEngine;

namespace FengShui.Api.Mapping;

/// <summary>
/// qi flow result to dto
/// </summary>
public static class QiFlowMapping
{
    /// <summary>
    /// the dto for a qi flow result
    /// </summary>
    /// <param name="result">what the search found</param>
    /// <returns>the dto</returns>
    public static QiFlowDTO ToDto(this QiFlowResult result)
    {
        return new QiFlowDTO
        {
            Path = result.Path.Select(s => new SquareDTO { Col = s.Col, Row = s.Row }).ToList(),
            Stuck = result.Stuck.Select(s => new SquareDTO { Col = s.Col, Row = s.Row }).ToList(),
            ReachesWindow = result.ReachesWindow
        };
    }
}