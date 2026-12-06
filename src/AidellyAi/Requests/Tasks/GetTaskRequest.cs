using System;

namespace AidellyAi.Requests.Tasks;

/// <summary>
/// The inputs of the GetTask operation.
/// </summary>
public sealed record GetTaskRequest
{
    /// <summary>
    /// Task ID.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
