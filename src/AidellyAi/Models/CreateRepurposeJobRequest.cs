using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record CreateRepurposeJobRequest
{
    [JsonPropertyName("sourceType")]
    public required RepurposeSourceType SourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// URL for <c>url</c>/<c>youtube</c>, storage ref for <c>pdf</c>, or row id for
    /// <c>aidelly_draft</c> / <c>aidelly_scheduled</c>. Required unless <c>sourceType</c>
    /// is <c>raw_text</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceRef")]
    public string? SourceRef { get; init; }

    /// <summary>
    /// Required when <c>sourceType</c> is <c>raw_text</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceText")]
    public string? SourceText { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceTitle")]
    public string? SourceTitle { get; init; }

    [JsonPropertyName("medium")]
    public required RepurposeMedium Medium
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Output shape ID — must be one of the valid shapes for the chosen
    /// <c>medium</c> (an invalid pair returns 400 listing the valid shapes):
    /// twitter: single_tweet | thread_3 | thread_5 | thread_10 | thread_script | long_form_article
    /// instagram: single_post | carousel_7 | reel_script
    /// linkedin: short_post | long_form_1500w | article | carousel_7
    /// tiktok: caption | video_script | shorts_script
    /// youtube: description | video_script | shorts_script
    /// pinterest: pin_description
    /// threads: single_post | thread_5
    /// facebook: short_post
    /// substack_newsletter: essay_800w | essay_2000w
    /// substack_note: note
    /// reddit_thread: post_title_and_body
    /// newsletter: issue_600w
    /// email: subject_and_body
    /// podcast: episode_outline | show_notes
    /// lead_resource: lead_magnet_outline | one_pager
    /// case_study: case_study_writeup
    /// bluesky: single_post | thread_3
    /// mastodon: single_post
    /// google_business: update_post
    /// </summary>
    [JsonPropertyName("shape")]
    [MinLength(1)]
    public required string Shape
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }
}
