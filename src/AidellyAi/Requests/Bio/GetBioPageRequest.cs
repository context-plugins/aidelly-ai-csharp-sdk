using System;

namespace AidellyAi.Requests.Bio;

/// <summary>
/// The inputs of the GetBioPage operation.
/// </summary>
public sealed record GetBioPageRequest
{
    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
