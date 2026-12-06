using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Type of content being queued
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ContentTypeAidellyPublicQueuesApi>))]
public sealed class ContentTypeAidellyPublicQueuesApi : OpenStringEnum<ContentTypeAidellyPublicQueuesApi>
{
    private ContentTypeAidellyPublicQueuesApi(string value) : base(value)
    {
    }

    public static readonly ContentTypeAidellyPublicQueuesApi GeneratedContent = new("generated_content");

    public static readonly ContentTypeAidellyPublicQueuesApi MediaItem = new("media_item");

    public static readonly ContentTypeAidellyPublicQueuesApi Draft = new("draft");

    public TResult Match<TResult>(Func<TResult> onGeneratedContent,
        Func<TResult> onMediaItem,
        Func<TResult> onDraft,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GeneratedContent => onGeneratedContent(),
            _ when this == MediaItem => onMediaItem(),
            _ when this == Draft => onDraft(),
            _ => otherwise(Value)
        };

    public void Match(Action onGeneratedContent, Action onMediaItem, Action onDraft, Action<string> otherwise)
    {
        if (this == GeneratedContent) onGeneratedContent();
        else if (this == MediaItem) onMediaItem();
        else if (this == Draft) onDraft();
        else otherwise(Value);
    }
}
