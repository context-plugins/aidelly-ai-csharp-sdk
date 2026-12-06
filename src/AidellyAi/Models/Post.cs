using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record Post
{
    /// <summary>
    /// Unique client-side ID for deduping retries
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// Social platform
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public string? Platform { get; init; }

    /// <summary>
    /// Platform account ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// ISO 8601 datetime with offset
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledAt")]
    public DateTimeOffset? ScheduledAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; } = "UTC";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    [MaxLength(300)]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("caption")]
    [StringLength(10000, MinimumLength = 1)]
    public string? Caption { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hashtags")]
    [MaxLength(30)]
    public IReadOnlyList<string>? Hashtags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mentions")]
    [MaxLength(30)]
    public IReadOnlyList<string>? Mentions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mediaUrl")]
    [MaxLength(2000)]
    public string? MediaUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contentType")]
    [MaxLength(40)]
    public string? ContentType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstComment")]
    [MaxLength(2200)]
    public string? FirstComment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dmAutomation")]
    public DmAutomation? DmAutomation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Post? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientId.ValueEquals(other.ClientId)
            && Platform.ValueEquals(other.Platform)
            && AccountId.ValueEquals(other.AccountId)
            && ScheduledAt.ValueEquals(other.ScheduledAt)
            && Timezone.ValueEquals(other.Timezone)
            && Title.ValueEquals(other.Title)
            && Caption.ValueEquals(other.Caption)
            && Hashtags.ValueEquals(other.Hashtags)
            && Mentions.ValueEquals(other.Mentions)
            && MediaUrl.ValueEquals(other.MediaUrl)
            && ContentType.ValueEquals(other.ContentType)
            && FirstComment.ValueEquals(other.FirstComment)
            && DmAutomation.ValueEquals(other.DmAutomation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientId);
        hash.AddValue(Platform);
        hash.AddValue(AccountId);
        hash.AddValue(ScheduledAt);
        hash.AddValue(Timezone);
        hash.AddValue(Title);
        hash.AddValue(Caption);
        hash.AddValue(Hashtags);
        hash.AddValue(Mentions);
        hash.AddValue(MediaUrl);
        hash.AddValue(ContentType);
        hash.AddValue(FirstComment);
        hash.AddValue(DmAutomation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
