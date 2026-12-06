using System;

namespace AidellyAi.Requests.Drafts;

/// <summary>
/// The inputs of the GetDraft operation.
/// </summary>
public sealed record GetDraftRequest
{
    /// <summary>
    /// Draft ID.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
