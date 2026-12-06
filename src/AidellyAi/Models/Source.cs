using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Core.Validation;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record Source
{
    [JsonPropertyName("platform")]
    public required string Platform
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional platform account ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("caption")]
    public string? Caption { get; init; } = "";

    /// <summary>
    /// Optional hashtags in source post
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hashtags")]
    public IReadOnlyList<string>? Hashtags { get; init; }

    /// <summary>
    /// Optional link in post
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link")]
    [Format(FormatKind.Uri)]
    public string? Link { get; init; }

    /// <summary>
    /// Optional title
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mediaKind")]
    public MediaKind? MediaKind { get; init; } = MediaKind.None;

    /// <summary>
    /// Optional scheduled publish time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledAt")]
    public DateTimeOffset? ScheduledAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Source? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Platform.ValueEquals(other.Platform)
            && AccountId.ValueEquals(other.AccountId)
            && Caption.ValueEquals(other.Caption)
            && Hashtags.ValueEquals(other.Hashtags)
            && Link.ValueEquals(other.Link)
            && Title.ValueEquals(other.Title)
            && MediaKind.ValueEquals(other.MediaKind)
            && ScheduledAt.ValueEquals(other.ScheduledAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Platform);
        hash.AddValue(AccountId);
        hash.AddValue(Caption);
        hash.AddValue(Hashtags);
        hash.AddValue(Link);
        hash.AddValue(Title);
        hash.AddValue(MediaKind);
        hash.AddValue(ScheduledAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
