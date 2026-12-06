using System;

namespace AidellyAi.Requests.Reports;

/// <summary>
/// The inputs of the GetReport operation.
/// </summary>
public sealed record GetReportRequest
{
    /// <summary>
    /// Report ID
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
