using System;

namespace AidellyAi.Requests.ConnectLinks;

/// <summary>
/// The inputs of the ListConnectLinkConnections operation.
/// </summary>
public sealed record ListConnectLinkConnectionsRequest
{
    public required Guid Id { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
