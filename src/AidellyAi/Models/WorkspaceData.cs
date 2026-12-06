using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record WorkspaceData
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("slug")]
    public string? Slug { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logoUrl")]
    public string? LogoUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("todaysQueueCount")]
    public int? TodaysQueueCount { get; init; }

    /// <summary>
    /// Failed posts in the last 24 hours.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedRecentCount")]
    public int? FailedRecentCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalsContentPending")]
    public int? ApprovalsContentPending { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalsTeamPending")]
    public int? ApprovalsTeamPending { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creditsUsedMtd")]
    public int? CreditsUsedMtd { get; init; }

    /// <summary>
    /// Up to 5 of today's scheduled posts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queueItems")]
    public IReadOnlyList<QueueItem>? QueueItems { get; init; }

    /// <summary>
    /// The next upcoming scheduled post (not bounded to today).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextScheduledPost")]
    public NextScheduledPost? NextScheduledPost { get; init; }

    /// <summary>
    /// Failed posts from the last 24 hours.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedItems")]
    public IReadOnlyList<FailedItem>? FailedItems { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inboxPendingCount")]
    public int? InboxPendingCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inboxCommentsCount")]
    public int? InboxCommentsCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inboxDmsCount")]
    public int? InboxDmsCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inboxCapExceeded")]
    public bool? InboxCapExceeded { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credits")]
    public Credits? Credits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WorkspaceData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Slug.ValueEquals(other.Slug)
            && LogoUrl.ValueEquals(other.LogoUrl)
            && TodaysQueueCount.ValueEquals(other.TodaysQueueCount)
            && FailedRecentCount.ValueEquals(other.FailedRecentCount)
            && ApprovalsContentPending.ValueEquals(other.ApprovalsContentPending)
            && ApprovalsTeamPending.ValueEquals(other.ApprovalsTeamPending)
            && CreditsUsedMtd.ValueEquals(other.CreditsUsedMtd)
            && QueueItems.ValueEquals(other.QueueItems)
            && NextScheduledPost.ValueEquals(other.NextScheduledPost)
            && FailedItems.ValueEquals(other.FailedItems)
            && InboxPendingCount.ValueEquals(other.InboxPendingCount)
            && InboxCommentsCount.ValueEquals(other.InboxCommentsCount)
            && InboxDmsCount.ValueEquals(other.InboxDmsCount)
            && InboxCapExceeded.ValueEquals(other.InboxCapExceeded)
            && Credits.ValueEquals(other.Credits)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Slug);
        hash.AddValue(LogoUrl);
        hash.AddValue(TodaysQueueCount);
        hash.AddValue(FailedRecentCount);
        hash.AddValue(ApprovalsContentPending);
        hash.AddValue(ApprovalsTeamPending);
        hash.AddValue(CreditsUsedMtd);
        hash.AddValue(QueueItems);
        hash.AddValue(NextScheduledPost);
        hash.AddValue(FailedItems);
        hash.AddValue(InboxPendingCount);
        hash.AddValue(InboxCommentsCount);
        hash.AddValue(InboxDmsCount);
        hash.AddValue(InboxCapExceeded);
        hash.AddValue(Credits);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
