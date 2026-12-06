using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record DraftsRequest
{
    /// <summary>
    /// Draft content / caption.
    /// </summary>
    [JsonPropertyName("text")]
    [StringLength(65000, MinimumLength = 1)]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Draft title (optional).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    [MaxLength(500)]
    public string? Title { get; init; }

    /// <summary>
    /// Primary platform (e.g., "twitter", "instagram"). Provide <c>platform</c> or a non-empty <c>platforms</c> array — one of the two is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    [MinLength(1)]
    public string? Platform { get; init; }

    /// <summary>
    /// List of platforms (optional, normalizes "x" to "twitter").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platforms")]
    public IReadOnlyList<string>? Platforms { get; init; }

    /// <summary>
    /// Media URLs (optional).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("media_urls")]
    [MaxLength(10)]
    public IReadOnlyList<string>? MediaUrls { get; init; }

    /// <summary>
    /// Draft composition type (default "post").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("draft_kind")]
    public DraftKindDraftsRequest? DraftKind { get; init; }

    /// <summary>
    /// ISO 8601 date/time for calendar placement (optional, does not schedule).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("draft_planned_for")]
    public DateTimeOffset? DraftPlannedFor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DraftsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Text.ValueEquals(other.Text)
            && Title.ValueEquals(other.Title)
            && Platform.ValueEquals(other.Platform)
            && Platforms.ValueEquals(other.Platforms)
            && MediaUrls.ValueEquals(other.MediaUrls)
            && DraftKind.ValueEquals(other.DraftKind)
            && DraftPlannedFor.ValueEquals(other.DraftPlannedFor)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Text);
        hash.AddValue(Title);
        hash.AddValue(Platform);
        hash.AddValue(Platforms);
        hash.AddValue(MediaUrls);
        hash.AddValue(DraftKind);
        hash.AddValue(DraftPlannedFor);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
