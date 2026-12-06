using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record DataBulkPostsEnvelope
{
    /// <summary>
    /// Number of posts accepted.
    /// </summary>
    [JsonPropertyName("created_count")]
    public required int CreatedCount { get; init; }

    /// <summary>
    /// Number of posts rejected. Non-zero implies HTTP 207.
    /// </summary>
    [JsonPropertyName("failed_count")]
    public required int FailedCount { get; init; }

    /// <summary>
    /// One entry per input post, in request order. Zip against the request array by <c>index</c>.
    /// </summary>
    [JsonPropertyName("results")]
    public required IReadOnlyList<Result> Results
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataBulkPostsEnvelope? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CreatedCount.ValueEquals(other.CreatedCount)
            && FailedCount.ValueEquals(other.FailedCount)
            && Results.ValueEquals(other.Results)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CreatedCount);
        hash.AddValue(FailedCount);
        hash.AddValue(Results);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
