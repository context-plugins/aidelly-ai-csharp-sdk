using System;

namespace AidellyAi.Requests.Reports;

/// <summary>
/// The inputs of the GetReportSchedule operation.
/// </summary>
public sealed record GetReportScheduleRequest
{
    /// <summary>
    /// Schedule ID
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
