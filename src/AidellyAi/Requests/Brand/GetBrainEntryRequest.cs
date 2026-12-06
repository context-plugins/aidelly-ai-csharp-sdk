using System;

namespace AidellyAi.Requests.Brand;

/// <summary>
/// The inputs of the GetBrainEntry operation.
/// </summary>
public sealed record GetBrainEntryRequest
{
    public required Guid Id { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
