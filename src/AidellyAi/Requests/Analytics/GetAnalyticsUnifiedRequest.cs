using System;

namespace AidellyAi.Requests.Analytics;

/// <summary>
/// The inputs of the GetAnalyticsUnified operation.
/// </summary>
public sealed record GetAnalyticsUnifiedRequest
{
    /// <summary>
    /// Start date (YYYY-MM-DD, required). ISO timestamps will be rejected.
    /// </summary>
    public required DateTimeOffset From { get; init; }

    /// <summary>
    /// End date (YYYY-MM-DD, required, inclusive). ISO timestamps will be rejected.
    /// </summary>
    public required DateTimeOffset To { get; init; }

    /// <summary>
    /// Comma-separated list of platforms to include (e.g. x,instagram,tiktok). If omitted, all platforms are returned.
    /// </summary>
    public string? Platforms { get; init; }
}
