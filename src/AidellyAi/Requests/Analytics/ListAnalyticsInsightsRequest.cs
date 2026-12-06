using System.ComponentModel.DataAnnotations;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Requests.Analytics;

/// <summary>
/// The inputs of the ListAnalyticsInsights operation.
/// </summary>
public sealed record ListAnalyticsInsightsRequest
{
    /// <summary>
    /// Comma-separated list of platforms to filter by (e.g. x,instagram).
    /// </summary>
    public string? Platforms { get; init; }

    /// <summary>
    /// Maximum number of insights to return. Default: 10
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 10;

    /// <summary>
    /// Filter by insight type (e.g. performance, content, engagement).
    /// </summary>
    public string? Type { get; init; }

    /// <summary>
    /// Filter by dismissed status. If omitted, returns both.
    /// </summary>
    public Dismissed? Dismissed { get; init; }

    /// <summary>
    /// Opaque cursor from a previous response's <c>next_cursor</c>. Treat it as opaque; its encoding is not part of the contract. Omit to start at the first page. When both <c>cursor</c> and offset-style parameters are sent, the cursor wins.
    /// </summary>
    [MaxLength(512)]
    public string? Cursor { get; init; }
}
