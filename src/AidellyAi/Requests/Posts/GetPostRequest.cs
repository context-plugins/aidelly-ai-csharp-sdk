using System;

namespace AidellyAi.Requests.Posts;

/// <summary>
/// The inputs of the GetPost operation.
/// </summary>
public sealed record GetPostRequest
{
    public required Guid Id { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }

    /// <summary>
    /// Optional brand scope override for brand-compatible API keys.
    /// </summary>
    public string? XAidellyBrandId { get; init; }
}
