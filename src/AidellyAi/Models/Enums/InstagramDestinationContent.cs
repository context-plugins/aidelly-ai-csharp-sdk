using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Instagram destination for posts. Use "stories" for Story-only or "post_stories" for feed + Story.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstagramDestinationContent>))]
public sealed class InstagramDestinationContent : OpenStringEnum<InstagramDestinationContent>
{
    private InstagramDestinationContent(string value) : base(value)
    {
    }

    public static readonly InstagramDestinationContent Post = new("post");

    public static readonly InstagramDestinationContent Stories = new("stories");

    public static readonly InstagramDestinationContent PostStories = new("post_stories");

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
