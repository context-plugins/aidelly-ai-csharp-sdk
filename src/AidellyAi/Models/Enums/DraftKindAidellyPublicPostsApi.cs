using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Indicates whether the composer authored a single post or a
/// thread. Optional — when omitted, threads are inferred from
/// <c>thread.parts.length &gt; 1</c>.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DraftKindAidellyPublicPostsApi>))]
public sealed class DraftKindAidellyPublicPostsApi : OpenStringEnum<DraftKindAidellyPublicPostsApi>
{
    private DraftKindAidellyPublicPostsApi(string value) : base(value)
    {
    }

    public static readonly DraftKindAidellyPublicPostsApi Post = new("post");

    public static readonly DraftKindAidellyPublicPostsApi Thread = new("thread");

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
