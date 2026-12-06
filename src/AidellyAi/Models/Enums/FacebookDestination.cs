using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Facebook-only destination. Use post for feed only, stories for a Page Story only, or post_stories for both. Behind the FACEBOOK_STORIES_ENABLED feature flag - requests that set it while the flag is off are rejected with a validation error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FacebookDestination>))]
public sealed class FacebookDestination : OpenStringEnum<FacebookDestination>
{
    private FacebookDestination(string value) : base(value)
    {
    }

    public static readonly FacebookDestination Post = new("post");

    public static readonly FacebookDestination Stories = new("stories");

    public static readonly FacebookDestination PostStories = new("post_stories");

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
