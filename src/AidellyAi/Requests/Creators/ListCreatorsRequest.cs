using System;
using AidellyAi.Models.Enums;

namespace AidellyAi.Requests.Creators;

/// <summary>
/// The inputs of the ListCreators operation.
/// </summary>
public sealed record ListCreatorsRequest
{
    public bool IncludeArchived { get; init; } = false;

    public PlatformAidellyPublicCreatorsApi? Platform { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
