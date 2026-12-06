using System;

namespace AidellyAi.Requests.PostApprovals;

/// <summary>
/// The inputs of the ListPostApprovalEvents operation.
/// </summary>
public sealed record ListPostApprovalEventsRequest
{
    public required Guid Id { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
