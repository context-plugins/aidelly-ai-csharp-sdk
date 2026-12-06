using System;

namespace AidellyAi.Requests.Approvals;

/// <summary>
/// The inputs of the GetApproval operation.
/// </summary>
public sealed record GetApprovalRequest
{
    public required Guid Id { get; init; }
}
