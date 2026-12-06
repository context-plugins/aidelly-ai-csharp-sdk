using System;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Requests.Activity;

/// <summary>
/// The inputs of the ListActivity operation.
/// </summary>
public sealed record ListActivityRequest
{
    /// <summary>
    /// Exact match on activity action (e.g., "post_created").
    /// </summary>
    public string? Action { get; init; }

    /// <summary>
    /// Filter by actor type.
    /// </summary>
    public ActorTypeListActivity? ActorType { get; init; }

    /// <summary>
    /// ISO 8601 timestamp; returns events at or after this time.
    /// </summary>
    public DateTimeOffset? Since { get; init; }

    /// <summary>
    /// ISO 8601 timestamp; returns events at or before this time.
    /// </summary>
    public DateTimeOffset? Until { get; init; }

    /// <summary>
    /// Page size (1–100, default 50).
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 50;

    /// <summary>
    /// Opaque cursor for next page (omit on first request).
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
