using System;

namespace AidellyAi.Requests.Ideas;

/// <summary>
/// The inputs of the ListIdeas operation.
/// </summary>
public sealed record ListIdeasRequest
{
    /// <summary>
    /// When <c>true</c>, archived ideas are included in the response.
    /// </summary>
    public bool IncludeArchived { get; init; } = false;

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
