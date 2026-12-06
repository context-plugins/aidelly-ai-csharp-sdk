using System;

namespace AidellyAi.Requests.Brand;

/// <summary>
/// The inputs of the GetBrandProfile operation.
/// </summary>
public sealed record GetBrandProfileRequest
{
    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
