using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record BrainEntriesRequestUpdateBrainEntry
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeEnum? Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    [StringLength(200, MinimumLength = 1)]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    [StringLength(5000, MinimumLength = 1)]
    public string? Content { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    [MaxLength(20)]
    public IReadOnlyList<string>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platforms")]
    [MaxLength(20)]
    public IReadOnlyList<string>? Platforms { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importance")]
    [Minimum(1)]
    [Maximum(10)]
    public int? Importance { get; init; }

    /// <summary>
    /// Pin or unpin the entry. pinned=true is not supported for agency entries (400 BRAIN_AGENCY_PIN_UNSUPPORTED); false unpins.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pinned")]
    public bool? Pinned { get; init; }

    /// <summary>
    /// End of validity (ISO 8601 date-time). REST callers may send null to clear it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("valid_until")]
    public DateTimeOffset? ValidUntil { get; init; }

    public virtual bool Equals(BrainEntriesRequestUpdateBrainEntry? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Title.ValueEquals(other.Title)
            && Content.ValueEquals(other.Content)
            && Tags.ValueEquals(other.Tags)
            && Platforms.ValueEquals(other.Platforms)
            && Importance.ValueEquals(other.Importance)
            && Pinned.ValueEquals(other.Pinned)
            && ValidUntil.ValueEquals(other.ValidUntil);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Title);
        hash.AddValue(Content);
        hash.AddValue(Tags);
        hash.AddValue(Platforms);
        hash.AddValue(Importance);
        hash.AddValue(Pinned);
        hash.AddValue(ValidUntil);

        return hash.ToHashCode();
    }
}
