using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record Draft
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonPropertyName("text")]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("platform")]
    public required string Platform
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("platforms")]
    public required IReadOnlyList<string> Platforms
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("media_urls")]
    public required IReadOnlyList<string> MediaUrls
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("draft_kind")]
    public DraftKind? DraftKind { get; init; }

    /// <summary>
    /// ISO 8601 date/time for calendar placement. Does not schedule the draft — drafts never publish.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("draft_planned_for")]
    public DateTimeOffset? DraftPlannedFor { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Draft? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Title.ValueEquals(other.Title)
            && Text.ValueEquals(other.Text)
            && Platform.ValueEquals(other.Platform)
            && Platforms.ValueEquals(other.Platforms)
            && MediaUrls.ValueEquals(other.MediaUrls)
            && DraftKind.ValueEquals(other.DraftKind)
            && DraftPlannedFor.ValueEquals(other.DraftPlannedFor)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Title);
        hash.AddValue(Text);
        hash.AddValue(Platform);
        hash.AddValue(Platforms);
        hash.AddValue(MediaUrls);
        hash.AddValue(DraftKind);
        hash.AddValue(DraftPlannedFor);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
