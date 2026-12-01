//-----the report to the dto the api sends back
using FengShui.Api.DTOs;
using FengShui.Api.Services;

namespace FengShui.Api.Mapping;

/// <summary>
/// consultation report to dto
/// </summary>
public static class ReportMapping
{
    /// <summary>
    /// the dto for a consultation report
    /// </summary>
    /// <param name="report">the before and after</param>
    /// <returns>the dto</returns>
    public static ReportDTO ToDto(this ConsultationReport report)
    {
        return new ReportDTO
        {
            LayoutId = report.Layout.Id,
            RequestId = report.Request?.Id,
            ClientName = report.Request?.Client?.Name,
            Concern = report.Request?.Concern.ToText(),
            RoomName = report.Layout.Room?.Name,
            StartHarmony = report.StartHarmony,
            Harmony = report.Now.Harmony,
            Fixed = report.Fixed.Select(v => v.ToDto()).ToList(),
            StillBroken = report.Now.Broken.Select(v => v.ToDto()).ToList()
        };
    }
}