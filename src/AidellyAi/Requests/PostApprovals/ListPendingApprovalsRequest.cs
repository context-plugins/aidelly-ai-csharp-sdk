using System;

namespace AidellyAi.Requests.PostApprovals;

/// <summary>
/// The inputs of the ListPendingApprovals operation.
/// </summary>
public sealed record ListPendingApprovalsRequest
{
    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
