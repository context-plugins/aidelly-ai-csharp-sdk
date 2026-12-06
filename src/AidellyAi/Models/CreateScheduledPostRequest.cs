using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record CreateScheduledPostRequest
{
    [JsonPropertyName("platform")]
    public required string Platform
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A provider account ID from <c>/accounts</c>, or a social connection UUID selector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_id")]
    public string? AccountId { get; init; }

    [JsonPropertyName("scheduled_at")]
    public required DateTimeOffset ScheduledAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; } = "UTC";

    /// <summary>
    /// Post content. <c>payload.media</c> accepts URL objects, objects with <c>media_id</c>, or bare media-library UUID strings owned by the selected workspace.
    /// <c>media[].type</c> accepts <c>image</c>, <c>video</c>, <c>gif</c>, or <c>document</c>, and is resolved from the media-library row when omitted (<c>application/pdf</c> → <c>document</c>).
    /// LinkedIn document posts attach one PDF (≤100 MB, ≤300 pages) as <c>media[].type = "document"</c>; documents on any other platform are rejected with <c>422</c>.
    /// </summary>
    [JsonPropertyName("payload")]
    public required IReadOnlyDictionary<string, JsonElement> Payload
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recycle")]
    [MaxLength(6)]
    public IReadOnlyList<RecycleEntry>? Recycle { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content_campaign_id")]
    public Guid? ContentCampaignId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateScheduledPostRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Platform.ValueEquals(other.Platform)
            && AccountId.ValueEquals(other.AccountId)
            && ScheduledAt.ValueEquals(other.ScheduledAt)
            && Timezone.ValueEquals(other.Timezone)
            && Payload.ValueEquals(other.Payload)
            && Recycle.ValueEquals(other.Recycle)
            && ContentCampaignId.ValueEquals(other.ContentCampaignId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Platform);
        hash.AddValue(AccountId);
        hash.AddValue(ScheduledAt);
        hash.AddValue(Timezone);
        hash.AddValue(Payload);
        hash.AddValue(Recycle);
        hash.AddValue(ContentCampaignId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
