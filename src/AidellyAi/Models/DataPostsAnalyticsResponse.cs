using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record DataPostsAnalyticsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("post_id")]
    public Guid? PostId { get; init; }

    /// <summary>
    /// Social platform (twitter, instagram, linkedin, etc.)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public string? Platform { get; init; }

    /// <summary>
    /// Platform-specific post ID; null if not yet published
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provider_post_id")]
    public string? ProviderPostId { get; init; }

    /// <summary>
    /// Aggregate metrics (null if post not published)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metrics")]
    public Metrics? Metrics { get; init; }

    /// <summary>
    /// Timestamp of last analytics sync
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_synced_at")]
    public DateTimeOffset? LastSyncedAt { get; init; }

    /// <summary>
    /// Daily breakdown (only if granularity=daily and from/to provided)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daily_series")]
    public IReadOnlyList<DailySeries>? DailySeries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataPostsAnalyticsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PostId.ValueEquals(other.PostId)
            && Platform.ValueEquals(other.Platform)
            && ProviderPostId.ValueEquals(other.ProviderPostId)
            && Metrics.ValueEquals(other.Metrics)
            && LastSyncedAt.ValueEquals(other.LastSyncedAt)
            && DailySeries.ValueEquals(other.DailySeries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PostId);
        hash.AddValue(Platform);
        hash.AddValue(ProviderPostId);
        hash.AddValue(Metrics);
        hash.AddValue(LastSyncedAt);
        hash.AddValue(DailySeries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
