using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record PublicAccount
{
    /// <summary>
    /// The account ID to pass as <c>account_id</c> when creating a post.
    /// For Facebook Pages and Instagram business accounts this is the platform's page/account ID.
    /// For LinkedIn companies this is the organization ID.
    /// For other platforms (TikTok, Twitter, YouTube) this is the connection UUID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// UUID of the parent social connection this account belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connection_id")]
    public Guid? ConnectionId { get; init; }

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

    /// <summary>
    /// <list type="bullet">
    ///   <item><description><c>personal</c> — personal user account (LinkedIn personal, TikTok, Twitter, YouTube, Bluesky, Threads, Pinterest)</description></item>
    ///   <item><description><c>page</c> — Facebook Page</description></item>
    ///   <item><description><c>business</c> — Instagram Business account</description></item>
    ///   <item><description><c>company</c> — LinkedIn Company page</description></item>
    ///   <item><description><c>organization</c> — Reserved for legacy LinkedIn organizations</description></item>
    ///   <item><description><c>location</c> — Google Business Profile location</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_type")]
    public AccountType? AccountType { get; init; }

    /// <summary>
    /// Display name of the account or page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Platform username or handle, if available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("username")]
    public string? Username { get; init; }

    /// <summary>
    /// Profile picture URL, if available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profile_picture_url")]
    public string? ProfilePictureUrl { get; init; }

    /// <summary>
    /// Whether this is the default account for its platform.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_default")]
    public bool? IsDefault { get; init; }

    /// <summary>
    /// Whether the connection has publish permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("can_publish")]
    public bool? CanPublish { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
