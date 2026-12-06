using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record CreatePostRequest
{
    /// <summary>
    /// Instagram-only destination. Use post for feed only, stories for Stories only, or post_stories for both feed and Stories.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instagram_destination")]
    public InstagramDestination? InstagramDestination { get; init; }

    /// <summary>
    /// Facebook-only destination. Use post for feed only, stories for a Page Story only, or post_stories for both. Behind the FACEBOOK_STORIES_ENABLED feature flag - requests that set it while the flag is off are rejected with a validation error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("facebook_destination")]
    public FacebookDestination? FacebookDestination { get; init; }

    /// <summary>
    /// Supported platform identifier. <c>twitter</c> and <c>x</c> map to the same surface;
    /// responses always normalize to <c>twitter</c>. <c>google_business</c> posts target
    /// a single Google Business Profile location identified by
    /// <c>platform_specific.locationName</c>. <c>mastodon</c> accounts are per-instance —
    /// the connected account carries its own <c>instance_url</c>.
    /// </summary>
    [JsonPropertyName("platform")]
    public required Platform Platform
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The account / sub-account this post should target. Format depends on platform:
    ///   - <b>facebook</b> — Page ID (numeric string from <c>/accounts</c>).
    ///   - <b>instagram</b> — Instagram Business Account ID.
    ///   - <b>linkedin</b> — connection ID for personal posts; LinkedIn organization URN for company posts.
    ///   - <b>google_business</b> — GBP location resource name. Either fully-qualified
    ///     <c>accounts/{accountId}/locations/{locationId}</c> or the relative
    ///     <c>locations/{locationId}</c> form. Fetch with <c>GET /accounts</c> (rows where
    ///     <c>account_type: location</c>).
    ///   - <b>twitter / bluesky / threads / tiktok / youtube / pinterest / mastodon</b> — single-account
    ///     platforms; <c>account_id</c> is optional and ignored.
    /// <para>
    /// When omitted, posts use the workspace-level default for that platform.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_id")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduled_at")]
    public DateTimeOffset? ScheduledAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, JsonElement>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonPropertyName("content")]
    public required Content Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual bool Equals(CreatePostRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstagramDestination.ValueEquals(other.InstagramDestination)
            && FacebookDestination.ValueEquals(other.FacebookDestination)
            && Platform.ValueEquals(other.Platform)
            && AccountId.ValueEquals(other.AccountId)
            && ScheduledAt.ValueEquals(other.ScheduledAt)
            && Timezone.ValueEquals(other.Timezone)
            && Metadata.ValueEquals(other.Metadata)
            && Content.ValueEquals(other.Content);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstagramDestination);
        hash.AddValue(FacebookDestination);
        hash.AddValue(Platform);
        hash.AddValue(AccountId);
        hash.AddValue(ScheduledAt);
        hash.AddValue(Timezone);
        hash.AddValue(Metadata);
        hash.AddValue(Content);

        return hash.ToHashCode();
    }
}
