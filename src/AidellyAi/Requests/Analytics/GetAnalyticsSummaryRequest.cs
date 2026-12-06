using System;
using System.ComponentModel.DataAnnotations;

namespace AidellyAi.Requests.Analytics;

/// <summary>
/// The inputs of the GetAnalyticsSummary operation.
/// </summary>
public sealed record GetAnalyticsSummaryRequest
{
    /// <summary>
    /// Time window in days (e.g. 7d, 30d). Min: 1d, Max: 365d. Default: 7d
    /// </summary>
    [RegularExpression("^\\d+d$")]
    public string Timeframe { get; init; } = "7d";

    /// <summary>
    /// ISO date string (YYYY-MM-DD). Overrides timeframe if provided.
    /// </summary>
    public DateTimeOffset? StartDate { get; init; }

    /// <summary>
    /// ISO date string (YYYY-MM-DD). End of range (inclusive).
    /// </summary>
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// Include AI-generated insights (if available).
    /// </summary>
    public bool IncludeInsights { get; init; } = true;

    /// <summary>
    /// Include recent activity logs (reserved for future use).
    /// </summary>
    public bool IncludeActivity { get; init; } = false;
}
