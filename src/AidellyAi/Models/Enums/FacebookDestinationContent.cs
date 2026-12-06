using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Facebook destination for posts. Use "stories" for a Page Story only or "post_stories" for feed + Story. Behind the FACEBOOK_STORIES_ENABLED feature flag.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FacebookDestinationContent>))]
public sealed class FacebookDestinationContent : OpenStringEnum<FacebookDestinationContent>
{
    private FacebookDestinationContent(string value) : base(value)
    {
    }

    public static readonly FacebookDestinationContent Post = new("post");

    public static readonly FacebookDestinationContent Stories = new("stories");

    public static readonly FacebookDestinationContent PostStories = new("post_stories");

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
