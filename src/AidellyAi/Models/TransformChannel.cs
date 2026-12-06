using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record TransformChannel
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("captionMode")]
    public CaptionMode? CaptionMode { get; init; }

    /// <summary>
    /// Custom caption for this channel
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("captionTemplate")]
    public string? CaptionTemplate { get; init; }

    /// <summary>
    /// Hashtags to add or override
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hashtagSwap")]
    public IReadOnlyList<string>? HashtagSwap { get; init; }

    /// <summary>
    /// Add UTM parameters to links
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appendUtm")]
    public bool? AppendUtm { get; init; }

    /// <summary>
    /// Media timing offset in seconds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offsetSeconds")]
    public double? OffsetSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TransformChannel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CaptionMode.ValueEquals(other.CaptionMode)
            && CaptionTemplate.ValueEquals(other.CaptionTemplate)
            && HashtagSwap.ValueEquals(other.HashtagSwap)
            && AppendUtm.ValueEquals(other.AppendUtm)
            && OffsetSeconds.ValueEquals(other.OffsetSeconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CaptionMode);
        hash.AddValue(CaptionTemplate);
        hash.AddValue(HashtagSwap);
        hash.AddValue(AppendUtm);
        hash.AddValue(OffsetSeconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
