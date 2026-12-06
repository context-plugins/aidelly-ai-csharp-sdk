using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// How the idea was started.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IdeaOrigin>))]
public sealed class IdeaOrigin : OpenStringEnum<IdeaOrigin>
{
    private IdeaOrigin(string value) : base(value)
    {
    }

    public static readonly IdeaOrigin Blank = new("blank");

    public static readonly IdeaOrigin Prompt = new("prompt");

    public static readonly IdeaOrigin TrendingTopic = new("trending_topic");

    public TResult Match<TResult>(Func<TResult> onBlank,
        Func<TResult> onPrompt,
        Func<TResult> onTrendingTopic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Blank => onBlank(),
            _ when this == Prompt => onPrompt(),
            _ when this == TrendingTopic => onTrendingTopic(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlank, Action onPrompt, Action onTrendingTopic, Action<string> otherwise)
    {
        if (this == Blank) onBlank();
        else if (this == Prompt) onPrompt();
        else if (this == TrendingTopic) onTrendingTopic();
        else otherwise(Value);
    }
}
