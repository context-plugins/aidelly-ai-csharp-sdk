using System;

namespace AidellyAi.Requests.ApprovalSettings;

/// <summary>
/// The inputs of the GetApprovalSettings operation.
/// </summary>
public sealed record GetApprovalSettingsRequest
{
    public required Guid WorkspaceId { get; init; }
}
