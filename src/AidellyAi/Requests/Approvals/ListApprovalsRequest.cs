using System.ComponentModel.DataAnnotations;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Requests.Approvals;

/// <summary>
/// The inputs of the ListApprovals operation.
/// </summary>
public sealed record ListApprovalsRequest
{
    /// <summary>
    /// Comma-separated approval statuses; use pending for work awaiting review.
    /// </summary>
    public string? Status { get; init; }

    [Minimum(1)]
    public int Page { get; init; } = 1;

    [Minimum(1)]
    [Maximum(50)]
    public int Limit { get; init; } = 10;

    /// <summary>
    /// Opaque cursor from a previous response's <c>next_cursor</c>. Treat it as opaque; its encoding is not part of the contract. Omit to start at the first page. When both <c>cursor</c> and offset-style parameters are sent, the cursor wins.
    /// </summary>
    [MaxLength(512)]
    public string? Cursor { get; init; }
}
