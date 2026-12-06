using System;

namespace AidellyAi.Requests.Inbox;

/// <summary>
/// The inputs of the GetInboxLead operation.
/// </summary>
public sealed record GetInboxLeadRequest
{
    /// <summary>
    /// Lead id (the agent conversation id).
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
