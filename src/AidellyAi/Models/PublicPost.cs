using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record PublicPost
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

    /// <summary>
    /// Supported platform identifier. <c>twitter</c> and <c>x</c> map to the same surface;
    /// responses always normalize to <c>twitter</c>. <c>google_business</c> posts target
    /// a single Google Business Profile location identified by
    /// <c>platform_specific.locationName</c>. <c>mastodon</c> accounts are per-instance —
    /// the connected account carries its own <c>instance_url</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public Platform? Platform { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_id")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public PostStatus? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduled_at")]
    public DateTimeOffset? ScheduledAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provider_post_id")]
    public string? ProviderPostId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error_code")]
    public string? ErrorCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    /// <summary>
    /// Set when Team Approvals holds or records a decision on the post.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approval_status")]
    public ApprovalStatus? ApprovalStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submitted_by_user_id")]
    public Guid? SubmittedByUserId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("submitted_for_approval_at")]
    public DateTimeOffset? SubmittedForApprovalAt { get; init; }

    /// <summary>
    /// The reviewer's reason when the post was rejected or sent back for changes. When the API key's user has the client role in the post's workspace, a reason written by a team reviewer (owner, admin or member) is returned as null; a reason from a client reviewer or a client review link is always returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rejection_reason")]
    public string? RejectionReason { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public IReadOnlyDictionary<string, JsonElement>? Content
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, JsonElement>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PublicPost? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Platform.ValueEquals(other.Platform)
            && AccountId.ValueEquals(other.AccountId)
            && Status.ValueEquals(other.Status)
            && ScheduledAt.ValueEquals(other.ScheduledAt)
            && Timezone.ValueEquals(other.Timezone)
            && ProviderPostId.ValueEquals(other.ProviderPostId)
            && ErrorCode.ValueEquals(other.ErrorCode)
            && Error.ValueEquals(other.Error)
            && ApprovalStatus.ValueEquals(other.ApprovalStatus)
            && SubmittedByUserId.ValueEquals(other.SubmittedByUserId)
            && SubmittedForApprovalAt.ValueEquals(other.SubmittedForApprovalAt)
            && RejectionReason.ValueEquals(other.RejectionReason)
            && Content.ValueEquals(other.Content)
            && Metadata.ValueEquals(other.Metadata)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Platform);
        hash.AddValue(AccountId);
        hash.AddValue(Status);
        hash.AddValue(ScheduledAt);
        hash.AddValue(Timezone);
        hash.AddValue(ProviderPostId);
        hash.AddValue(ErrorCode);
        hash.AddValue(Error);
        hash.AddValue(ApprovalStatus);
        hash.AddValue(SubmittedByUserId);
        hash.AddValue(SubmittedForApprovalAt);
        hash.AddValue(RejectionReason);
        hash.AddValue(Content);
        hash.AddValue(Metadata);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
