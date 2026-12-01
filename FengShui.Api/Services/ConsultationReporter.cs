//--------before and after: runs the rules engine on the messy start and on the saved layout, then compares
using FengShui.Api.Models;
using FengShui.Api.Repositories;
using FengShui.Api.RulesEngine;

namespace FengShui.Api.Services;

/// <summary>
/// makes consultation reports by combining the request, its starting layout and the rules engine
/// </summary>
/// <param name="requests">where requests and their starting layouts are stored</param>
/// <param name="checker">the rules engine</param>
public class ConsultationReporter(IRequestRepository requests, ILayoutChecker checker) : IConsultationReporter
{
    /// <inheritdoc />
    public async Task<ConsultationReport> BuildAsync(Layout layout)
    {
        //---the request brings the client's name, their concern and what they own
        var request = layout.RequestId is int requestId
            ? await requests.GetWithDetailsAsync(requestId)
            : null;

        var placements = (layout.Placements ?? new List<Placement>()).ToList();
        var now = await checker.CheckAsync(layout.Room, placements, request);

        //------your own room has no messy start to compare with, so before and after are the same
        if (request == null)
            return new ConsultationReport(layout, null, now.Harmony, now, []);

        var start = await requests.GetStartLayoutAsync(request.Id);
        var startPieces = (start?.Placements ?? new List<Placement>()).ToList();
        var before = await checker.CheckAsync(layout.Room, startPieces, request);

        //-----a rule is fixed if it was broken in the messy room and the new layout keeps it
        var brokenBefore = before.Broken.Select(v => v.Rule.Code).ToHashSet();
        var fixedRules = now.Kept.Where(v => brokenBefore.Contains(v.Rule.Code)).ToList();

        return new ConsultationReport(layout, request, before.Harmony, now, fixedRules);
    }
}