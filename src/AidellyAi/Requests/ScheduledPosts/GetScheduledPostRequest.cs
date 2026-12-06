using System;

namespace AidellyAi.Requests.ScheduledPosts;

/// <summary>
/// The inputs of the GetScheduledPost operation.
/// </summary>
public sealed record GetScheduledPostRequest
{
    public required Guid Id { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
