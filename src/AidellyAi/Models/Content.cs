using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Validation;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.AnyOf;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record Content
{
    [JsonPropertyName("text")]
    [MinLength(1)]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Media attachments. Supplying multiple items automatically creates a carousel/slideshow on platforms that support it (Instagram, Facebook, TikTok).
    /// Use <c>read_url</c> returned by <c>POST /media/upload-url</c> for each <c>media[].url</c>.
    /// Truncated or corrupt images are rejected at upload and publish preflight with a clear validation error.
    /// When <c>type</c> is omitted it is resolved from the media-library row (<c>application/pdf</c> → <c>document</c>), so an uploaded PDF is no longer stored as an image.
    /// - <b>Instagram</b>: 2–10 images → carousel; 1 video → reel (or <c>platform_specific.contentType: "reel"</c>)
    /// - <b>TikTok</b>: all images → photo carousel; 1 video → video post or draft
    /// - <b>Facebook</b>: 2+ images → carousel; 1 video → video post
    /// - <b>LinkedIn</b>: one <c>type: "document"</c> PDF (≤100 MB, ≤300 pages) → swipeable document post. Documents are LinkedIn-only and cannot be mixed with images or videos; other platforms return <c>422 PUBLIC_API_DOCUMENT_UNSUPPORTED_PLATFORM</c>. The size and format checks run at create time; the page-count check runs at publish.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("media")]
    [MaxLength(10)]
    public IReadOnlyList<MediumContentAnyOf>? Media { get; init; }

    /// <summary>
    /// Agent-friendly alias for image URLs. Prefer <c>content.media[].url</c> for new calls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("media_urls")]
    [MaxLength(10)]
    public IReadOnlyList<string>? MediaUrls { get; init; }

    /// <summary>
    /// Single image URL alias. Prefer <c>content.media[].url</c> for new calls.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("image_url")]
    [Format(FormatKind.Uri)]
    public string? ImageUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link")]
    [Format(FormatKind.Uri)]
    public string? Link { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hashtags")]
    [MaxLength(30)]
    public IReadOnlyList<string>? Hashtags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mentions")]
    [MaxLength(30)]
    public IReadOnlyList<string>? Mentions { get; init; }

    /// <summary>
    /// Instagram destination for posts. Use "stories" for Story-only or "post_stories" for feed + Story.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instagram_destination")]
    public InstagramDestinationContent? InstagramDestination { get; init; }

    /// <summary>
    /// Facebook destination for posts. Use "stories" for a Page Story only or "post_stories" for feed + Story. Behind the FACEBOOK_STORIES_ENABLED feature flag.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("facebook_destination")]
    public FacebookDestinationContent? FacebookDestination { get; init; }

    /// <summary>
    /// Platform-specific options. Supported fields per platform:
    /// <para>
    /// <b>Instagram</b>
    /// - <c>contentType</c> (<c>string</c>): <c>"post"</c> | <c>"reel"</c> | <c>"story"</c>. Defaults to <c>"reel"</c> for a single video, <c>"carousel"</c> for multiple images, <c>"post"</c> otherwise.
    /// - <c>instagramDestination</c> / <c>instagram_destination</c> (<c>string</c>): <c>"post"</c> | <c>"stories"</c> | <c>"post_stories"</c>. Use <c>stories</c> for Story-only or <c>post_stories</c> for feed + Story.
    /// - <c>reelOptions.shareToFeed</c> (<c>boolean</c>): Share reel to feed. Default <c>true</c>.
    /// - <c>reelOptions.trialReel.enabled</c> (<c>boolean</c>): Publish as a trial reel to non-followers first. When enabled, <c>shareToFeed</c> is forced to <c>false</c>.
    /// - <c>reelOptions.trialReel.graduationStrategy</c> (<c>string</c>): Required for trial reels. <c>"MANUAL"</c> graduates in Instagram; <c>"SS_PERFORMANCE"</c> graduates automatically based on performance.
    /// </para>
    /// <para>
    /// <b>TikTok</b>
    /// - <c>postMode</c> (<c>string</c>): <c>"direct"</c> (publish immediately) | <c>"draft"</c> (save to inbox for review). Default <c>"direct"</c>.
    /// - <c>postAsDraft</c> (<c>boolean</c>): Shorthand for <c>postMode: "draft"</c>.
    /// - <c>title</c> (<c>string</c>): Optional title shown in the TikTok inbox when posting as draft.
    /// - Aliases accepted for agents and normalized to camelCase: <c>post_mode</c>, <c>post_as_draft</c>, <c>publish_immediately</c>.
    /// - <c>photos</c> (<c>array</c>): For photo carousels — array of <c>{ url, order, caption? }</c> objects (max 35). When all media items are images, TikTok automatically creates a photo carousel.
    /// - <c>allowComments</c> (<c>boolean</c>), <c>allowDuet</c> (<c>boolean</c>), <c>allowStitch</c> (<c>boolean</c>): Interaction controls.
    /// </para>
    /// <para>
    /// <b>Facebook</b>
    /// - <c>fbPostType</c> (<c>string</c>): <c>"photo"</c> | <c>"carousel"</c>. Post type. <c>"carousel"</c> enables multi-card experience with child attachments. Defaults to <c>"photo"</c>.
    /// - <c>fbCarouselLink</c> (<c>string</c>): Destination link for all cards in a carousel. Required when <c>fbPostType="carousel"</c>.
    /// - <c>fbCarouselCards</c> (<c>array</c>): Optional per-card copy for carousel posts. Array of objects with <c>name</c> and <c>description</c> strings (max 5 items), index-aligned with media attachments. Example: <c>[{ name: "Card 1", description: "First card" }, { name: "Card 2", description: "Second card" }]</c>.
    /// - <c>enableFirstComment</c> (<c>boolean</c>): Post an auto-comment after publishing.
    /// - <c>firstCommentText</c> (<c>string</c>): Text for the auto-comment.
    /// - <c>facebookDestination</c> / <c>facebook_destination</c> (<c>string</c>): <c>"post"</c> | <c>"stories"</c> | <c>"post_stories"</c>. Publishes a Page Story via <c>/photo_stories</c> or <c>/video_stories</c>. Story media must be 9:16; videos 3-60s (MP4/MOV); photos JPEG/PNG/BMP/GIF/TIFF under 10MB. Behind the <c>FACEBOOK_STORIES_ENABLED</c> feature flag.
    /// </para>
    /// <para>
    /// <b>Facebook Carousel Behavior (backward compatible)</b>
    /// Set <c>fbPostType="carousel"</c> to opt in to carousel format. When <c>fbPostType</c> is absent or set to <c>"photo"</c>, the default behavior is used (single photo or video post). Absent or <c>"photo"</c> = backward compatible behavior.
    /// </para>
    /// <para>
    /// <b>Pinterest</b>
    /// - <c>board_id</c> / <c>boardId</c> (<c>string</c>): Board id returned by <c>GET /accounts/pinterest/boards</c>. When omitted, Aidelly resolves a board in this order: (1) value in the request payload, (2) board saved on the connected Pinterest account (<c>platform_specific</c>), (3) workspace posting default, (4) user-level posting default. Publishing fails preflight if no board can be resolved.
    /// </para>
    /// <para>
    /// <b>LinkedIn</b>
    /// - <c>contentType</c> (<c>string</c>): <c>"post"</c> | <c>"image"</c> | <c>"video"</c> — auto-detected from media if not specified.
    /// </para>
    /// <para>
    /// <b>Threads</b>
    /// - <c>replyControl</c> (<c>string</c>): <c>"everyone"</c> | <c>"accounts_you_follow"</c> | <c>"mentioned_only"</c>. Maps to the Threads API <c>reply_control</c> field. Defaults to the connection's saved Threads posting default, then <c>"everyone"</c>.
    /// - <c>topicTag</c> (<c>string</c>): A single topic tag (Threads accepts at most one per post). Maps to <c>topic_tag</c>.
    /// - <c>allowlistedCountryCodes</c> (<c>string[]</c>): ISO-3166 alpha-2 country codes that are allowed to see the post. Maps to <c>allowlisted_country_codes</c>. Empty array publishes globally.
    /// - <c>linkAttachmentUrl</c> (<c>string</c>): URL to attach as the canonical link preview. Maps to <c>link_attachment</c>.
    /// </para>
    /// <para>
    /// <b>Google Business</b> (<c>google_business</c>)
    /// - <c>locationName</c> (<c>string</c>, required): Full GBP location resource name, e.g. <c>accounts/{accountId}/locations/{locationId}</c>. Use the <c>id</c> from <c>/accounts</c> for a <c>google_business</c> row. Falls back to the connection's saved default location when omitted.
    /// - <c>topicType</c> (<c>string</c>): <c>"STANDARD"</c> | <c>"EVENT"</c> | <c>"OFFER"</c> | <c>"ALERT"</c>. Defaults to <c>"STANDARD"</c>.
    /// - <c>languageCode</c> (<c>string</c>): BCP-47 language tag (e.g. <c>"en-US"</c>). Defaults to <c>"en-US"</c>.
    /// - <c>callToActionType</c> (<c>string</c>): <c>"BOOK"</c> | <c>"ORDER"</c> | <c>"SHOP"</c> | <c>"LEARN_MORE"</c> | <c>"SIGN_UP"</c> | <c>"CALL"</c>. Adds a CTA button to STANDARD posts only.
    /// - <c>callToActionUrl</c> (<c>string</c>): Required for every CTA except <c>CALL</c>, which uses the phone number on the Business Profile.
    /// - <c>event</c> (<c>object</c>, required when <c>topicType</c> is <c>"EVENT"</c>): <c>{ title, schedule }</c> where <c>schedule</c> accepts ISO <c>start</c>/<c>end</c> strings or Google date/time objects (<c>startDate</c>, <c>startTime</c>, <c>endDate</c>, <c>endTime</c>).
    /// - <c>offer</c> (<c>object</c>, required when <c>topicType</c> is <c>"OFFER"</c>): <c>{ schedule, couponCode?, redeemOnlineUrl?, termsConditions? }</c>.
    /// - <c>alertType</c> (<c>string</c>, required when <c>topicType</c> is <c>"ALERT"</c>): Currently <c>"COVID_19"</c>.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform_specific")]
    public PlatformSpecific? PlatformSpecific { get; init; }

    /// <summary>
    /// Alias for <c>platform_specific</c> (agent compatibility).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformSpecific")]
    public IReadOnlyDictionary<string, JsonElement>? PlatformSpecific2
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Auto-posts a comment on the published post. Honored on platforms
    /// whose <c>capabilities.firstComment</c> is true (Facebook, Instagram,
    /// LinkedIn, YouTube, X, Bluesky, Threads).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("first_comment")]
    public FirstComment? FirstComment { get; init; }

    /// <summary>
    /// Native thread composition. Honored on platforms whose
    /// <c>capabilities.thread</c> is true (X, Bluesky, Threads). Each part
    /// publishes as a reply chained off the previous one. <c>parts[0]</c>
    /// is the root post and shares text with <c>content.text</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thread")]
    public ThreadModel? Thread { get; init; }

    /// <summary>
    /// Indicates whether the composer authored a single post or a
    /// thread. Optional — when omitted, threads are inferred from
    /// <c>thread.parts.length &gt; 1</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("draft_kind")]
    public DraftKindAidellyPublicPostsApi? DraftKind { get; init; }

    public virtual bool Equals(Content? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Text.ValueEquals(other.Text)
            && Media.ValueEquals(other.Media)
            && MediaUrls.ValueEquals(other.MediaUrls)
            && ImageUrl.ValueEquals(other.ImageUrl)
            && Link.ValueEquals(other.Link)
            && Title.ValueEquals(other.Title)
            && Hashtags.ValueEquals(other.Hashtags)
            && Mentions.ValueEquals(other.Mentions)
            && InstagramDestination.ValueEquals(other.InstagramDestination)
            && FacebookDestination.ValueEquals(other.FacebookDestination)
            && PlatformSpecific.ValueEquals(other.PlatformSpecific)
            && PlatformSpecific2.ValueEquals(other.PlatformSpecific2)
            && FirstComment.ValueEquals(other.FirstComment)
            && Thread.ValueEquals(other.Thread)
            && DraftKind.ValueEquals(other.DraftKind);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Text);
        hash.AddValue(Media);
        hash.AddValue(MediaUrls);
        hash.AddValue(ImageUrl);
        hash.AddValue(Link);
        hash.AddValue(Title);
        hash.AddValue(Hashtags);
        hash.AddValue(Mentions);
        hash.AddValue(InstagramDestination);
        hash.AddValue(FacebookDestination);
        hash.AddValue(PlatformSpecific);
        hash.AddValue(PlatformSpecific2);
        hash.AddValue(FirstComment);
        hash.AddValue(Thread);
        hash.AddValue(DraftKind);

        return hash.ToHashCode();
    }
}
