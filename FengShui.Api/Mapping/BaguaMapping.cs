//---bagua boxes to the dto the api sends back
using FengShui.Api.DTOs;
using FengShui.Api.RulesEngine;

namespace FengShui.Api.Mapping;

/// <summary>
/// bagua box to dto
/// </summary>
public static class BaguaMapping
{
    /// <summary>
    /// the dto for one bagua area
    /// </summary>
    /// <param name="box">the area and its squares</param>
    /// <returns>the dto</returns>
    public static BaguaAreaDTO ToDto(this BaguaBox box)
    {
        return new BaguaAreaDTO
        {
            Area = box.Area.Label(),
            FromCol = box.FromCol,
            ToCol = box.ToCol,
            FromRow = box.FromRow,
            ToRow = box.ToRow
        };
    }
}