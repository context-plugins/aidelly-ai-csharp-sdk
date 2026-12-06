using System;
using AidellyAi.Models.Enums;

namespace AidellyAi.Requests.Posts;

/// <summary>
/// The inputs of the GetPostAnalytics operation.
/// </summary>
public sealed record GetPostAnalyticsRequest
{
    public required Guid Id { get; init; }

    public Granularity? Granularity { get; init; }

    /// <summary>
    /// Start date for daily series (requires granularity=daily)
    /// </summary>
    public DateTimeOffset? From { get; init; }

    /// <summary>
    /// End date for daily series (requires granularity=daily)
    /// </summary>
    public DateTimeOffset? To { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }

    /// <summary>
    /// Optional brand scope override for brand-compatible API keys.
    /// </summary>
    public string? XAidellyBrandId { get; init; }
}
