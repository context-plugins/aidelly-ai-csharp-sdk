using System;

namespace AidellyAi.Requests.Workspaces;

/// <summary>
/// The inputs of the ListWorkspaceMembers operation.
/// </summary>
public sealed record ListWorkspaceMembersRequest
{
    public required Guid WorkspaceId { get; init; }
}
