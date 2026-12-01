//------the composition service, it pulls the layouts, the request and the rules engine together
using FengShui.Api.Models;

namespace FengShui.Api.Services;

/// <summary>
/// builds the consultation report for a saved layout
/// </summary>
public interface IConsultationReporter
{
    /// <summary>
    /// checks the client's starting layout and the saved one, then compares them
    /// </summary>
    /// <param name="layout">the saved layout, with its room and pieces loaded</param>
    /// <returns>the before and after</returns>
    Task<ConsultationReport> BuildAsync(Layout layout);
}