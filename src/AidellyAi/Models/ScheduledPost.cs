using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record ScheduledPost
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("platform")]
    public required string Platform
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_id")]
    public string? AccountId { get; init; }

    [JsonPropertyName("scheduled_at")]
    public required DateTimeOffset ScheduledAt { get; init; }

    [JsonPropertyName("timezone")]
    public required string Timezone
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required StatusScheduledPost Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approval_status")]
    public ScheduledPostApprovalStatus? ApprovalStatus { get; init; }

    /// <summary>
    /// Set when this row is a recycle child of another post.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_post_id")]
    public Guid? SourcePostId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recycle")]
    [MaxLength(6)]
    public IReadOnlyList<RecycleEntry>? Recycle { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content_campaign_id")]
    public Guid? ContentCampaignId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payload")]
    public IReadOnlyDictionary<string, JsonElement>? Payload
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScheduledPost? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Platform.ValueEquals(other.Platform)
            && AccountId.ValueEquals(other.AccountId)
            && ScheduledAt.ValueEquals(other.ScheduledAt)
            && Timezone.ValueEquals(other.Timezone)
            && Status.ValueEquals(other.Status)
            && ApprovalStatus.ValueEquals(other.ApprovalStatus)
            && SourcePostId.ValueEquals(other.SourcePostId)
            && Recycle.ValueEquals(other.Recycle)
            && ContentCampaignId.ValueEquals(other.ContentCampaignId)
            && Payload.ValueEquals(other.Payload)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Platform);
        hash.AddValue(AccountId);
        hash.AddValue(ScheduledAt);
        hash.AddValue(Timezone);
        hash.AddValue(Status);
        hash.AddValue(ApprovalStatus);
        hash.AddValue(SourcePostId);
        hash.AddValue(Recycle);
        hash.AddValue(ContentCampaignId);
        hash.AddValue(Payload);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
