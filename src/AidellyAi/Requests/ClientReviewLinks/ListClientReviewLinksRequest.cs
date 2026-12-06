using System;

namespace AidellyAi.Requests.ClientReviewLinks;

/// <summary>
/// The inputs of the ListClientReviewLinks operation.
/// </summary>
public sealed record ListClientReviewLinksRequest
{
    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
