using System;

namespace AidellyAi.Requests.Workspaces;

/// <summary>
/// The inputs of the GetWorkspace operation.
/// </summary>
public sealed record GetWorkspaceRequest
{
    public required Guid WorkspaceId { get; init; }
}
