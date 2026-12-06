using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Validation;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Models;

public record PlanLimitErrorDetails
{
    [JsonPropertyName("limit_key")]
    public required string LimitKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("plan_tier")]
    public required string PlanTier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("current_usage")]
    public required int? CurrentUsage { get; init; }

    [JsonPropertyName("limit")]
    public required int? Limit { get; init; }

    [JsonPropertyName("reset_at")]
    public required DateTimeOffset? ResetAt { get; init; }

    [JsonPropertyName("recommended_plan")]
    public required string? RecommendedPlan { get; init; }

    [JsonPropertyName("upgrade_url")]
    [Format(FormatKind.Uri)]
    public required string UpgradeUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
