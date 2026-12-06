using System;

namespace AidellyAi.Requests.Competitors;

/// <summary>
/// The inputs of the ListCompetitors operation.
/// </summary>
public sealed record ListCompetitorsRequest
{
    public bool IncludeArchived { get; init; } = false;

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
