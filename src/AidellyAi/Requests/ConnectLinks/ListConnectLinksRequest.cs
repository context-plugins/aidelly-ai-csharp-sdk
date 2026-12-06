using System;

namespace AidellyAi.Requests.ConnectLinks;

/// <summary>
/// The inputs of the ListConnectLinks operation.
/// </summary>
public sealed record ListConnectLinksRequest
{
    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
