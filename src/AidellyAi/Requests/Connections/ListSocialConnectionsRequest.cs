using System;

namespace AidellyAi.Requests.Connections;

/// <summary>
/// The inputs of the ListSocialConnections operation.
/// </summary>
public sealed record ListSocialConnectionsRequest
{
    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }

    /// <summary>
    /// Optional brand scope override for brand-compatible API keys.
    /// </summary>
    public string? XAidellyBrandId { get; init; }
}
