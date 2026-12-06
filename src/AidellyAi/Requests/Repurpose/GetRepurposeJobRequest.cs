using System;

namespace AidellyAi.Requests.Repurpose;

/// <summary>
/// The inputs of the GetRepurposeJob operation.
/// </summary>
public sealed record GetRepurposeJobRequest
{
    public required Guid Id { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
