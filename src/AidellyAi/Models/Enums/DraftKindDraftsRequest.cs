using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Draft composition type (default "post").
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DraftKindDraftsRequest>))]
public sealed class DraftKindDraftsRequest : OpenStringEnum<DraftKindDraftsRequest>
{
    private DraftKindDraftsRequest(string value) : base(value)
    {
    }

    public static readonly DraftKindDraftsRequest Post = new("post");

    public static readonly DraftKindDraftsRequest Thread = new("thread");

    public TResult Match<TResult>(Func<TResult> onPost, Func<TResult> onThread, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Post => onPost(),
            _ when this == Thread => onThread(),
            _ => otherwise(Value)
        };

    public void Match(Action onPost, Action onThread, Action<string> otherwise)
    {
        if (this == Post) onPost();
        else if (this == Thread) onThread();
        else otherwise(Value);
    }
}
