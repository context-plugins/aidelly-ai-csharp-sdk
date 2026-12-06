using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record AnalyticsInsightsRequest
{
    /// <summary>
    /// Platforms to analyze for insights.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platforms")]
    public IReadOnlyList<string>? Platforms { get; init; }

    /// <summary>
    /// If true, force regeneration even if insights exist.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("regenerate")]
    public bool? Regenerate { get; init; }

    /// <summary>
    /// Opt in to the AI period coach: patterns across the period's posts (what to repeat, change, and test next).
    /// Costs 12 AI credits per run, charged to the API key's user. Default false keeps the free rule-based insights.
    /// Needs enough published posts; with too little data, or while the coach is not enabled, the response is the
    /// rule-based insights plus <c>coachUnavailable</c> and nothing is charged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coach")]
    public bool? Coach { get; init; } = false;

    /// <summary>
    /// Coach only. First day (YYYY-MM-DD). Defaults to 30 days before date_to; the range is at most 90 days.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("date_from")]
    public DateTimeOffset? DateFrom { get; init; }

    /// <summary>
    /// Coach only. Last day (YYYY-MM-DD, not in the future). Defaults to today (UTC).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("date_to")]
    public DateTimeOffset? DateTo { get; init; }

    /// <summary>
    /// Coach only. Limit the coach to one platform (e.g. instagram, x). When omitted and <c>platforms</c> has exactly one entry, that entry is used; otherwise the coach runs across all platforms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public string? Platform { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AnalyticsInsightsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Platforms.ValueEquals(other.Platforms)
            && Regenerate.ValueEquals(other.Regenerate)
            && Coach.ValueEquals(other.Coach)
            && DateFrom.ValueEquals(other.DateFrom)
            && DateTo.ValueEquals(other.DateTo)
            && Platform.ValueEquals(other.Platform)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Platforms);
        hash.AddValue(Regenerate);
        hash.AddValue(Coach);
        hash.AddValue(DateFrom);
        hash.AddValue(DateTo);
        hash.AddValue(Platform);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
