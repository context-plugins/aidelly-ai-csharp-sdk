using System;
using System.ComponentModel.DataAnnotations;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Requests.Drafts;

/// <summary>
/// The inputs of the ListDrafts operation.
/// </summary>
public sealed record ListDraftsRequest
{
    /// <summary>
    /// Platform name to filter by (e.g., "twitter", "instagram").
    /// </summary>
    public string? Platform { get; init; }

    /// <summary>
    /// Page size (1–100).
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 25;

    /// <summary>
    /// Pagination offset (≥ 0).
    /// </summary>
    [Minimum(0)]
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Opaque cursor from a previous response's <c>next_cursor</c>. Treat it as opaque; its encoding is not part of the contract. Omit to start at the first page. When both <c>cursor</c> and offset-style parameters are sent, the cursor wins.
    /// </summary>
    [MaxLength(512)]
    public string? Cursor { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
