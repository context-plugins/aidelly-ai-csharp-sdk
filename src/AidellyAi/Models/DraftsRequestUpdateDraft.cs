using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record DraftsRequestUpdateDraft
{
    /// <summary>
    /// Draft content / caption.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    [StringLength(65000, MinimumLength = 1)]
    public string? Text { get; init; }

    /// <summary>
    /// Draft title.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    [MaxLength(500)]
    public string? Title { get; init; }

    /// <summary>
    /// Media URLs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("media_urls")]
    [MaxLength(10)]
    public IReadOnlyList<string>? MediaUrls { get; init; }

    /// <summary>
    /// Draft composition type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("draft_kind")]
    public DraftKindDraftsRequestUpdateDraft? DraftKind { get; init; }

    /// <summary>
    /// ISO 8601 date/time for calendar placement (null clears it).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("draft_planned_for")]
    public DateTimeOffset? DraftPlannedFor { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DraftsRequestUpdateDraft? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Text.ValueEquals(other.Text)
            && Title.ValueEquals(other.Title)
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
        hash.AddValue(MediaUrls);
        hash.AddValue(DraftKind);
        hash.AddValue(DraftPlannedFor);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
