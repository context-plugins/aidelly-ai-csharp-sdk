using System;

namespace AidellyAi.Requests.Usage;

/// <summary>
/// The inputs of the GetUsage operation.
/// </summary>
public sealed record GetUsageRequest
{
    public DateTimeOffset? From { get; init; }

    public DateTimeOffset? To { get; init; }
}
