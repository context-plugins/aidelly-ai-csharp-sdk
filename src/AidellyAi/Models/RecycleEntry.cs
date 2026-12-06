using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record RecycleEntry
{
    [JsonPropertyName("kind")]
    public required Kind Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Seconds after the source publishes when this recycle fires.
    /// </summary>
    [JsonPropertyName("offset_seconds")]
    [Minimum(3600)]
    [Maximum(31536000)]
    public required int OffsetSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
