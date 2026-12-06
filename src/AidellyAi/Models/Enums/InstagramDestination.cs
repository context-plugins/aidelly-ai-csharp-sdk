using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Instagram-only destination. Use post for feed only, stories for Stories only, or post_stories for both feed and Stories.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstagramDestination>))]
public sealed class InstagramDestination : OpenStringEnum<InstagramDestination>
{
    private InstagramDestination(string value) : base(value)
    {
    }

    public static readonly InstagramDestination Post = new("post");

    public static readonly InstagramDestination Stories = new("stories");

    public static readonly InstagramDestination PostStories = new("post_stories");

    public TResult Match<TResult>(Func<TResult> onPost,
        Func<TResult> onStories,
        Func<TResult> onPostStories,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Post => onPost(),
            _ when this == Stories => onStories(),
            _ when this == PostStories => onPostStories(),
            _ => otherwise(Value)
        };

    public void Match(Action onPost, Action onStories, Action onPostStories, Action<string> otherwise)
    {
        if (this == Post) onPost();
        else if (this == Stories) onStories();
        else if (this == PostStories) onPostStories();
        else otherwise(Value);
    }
}
