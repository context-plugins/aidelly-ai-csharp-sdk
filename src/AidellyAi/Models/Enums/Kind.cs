using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Kind>))]
public sealed class Kind : OpenStringEnum<Kind>
{
    private Kind(string value) : base(value)
    {
    }

    public static readonly Kind Repost = new("repost");

    public static readonly Kind Reshare = new("reshare");

    public TResult Match<TResult>(Func<TResult> onRepost, Func<TResult> onReshare, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Repost => onRepost(),
            _ when this == Reshare => onReshare(),
            _ => otherwise(Value)
        };

    public void Match(Action onRepost, Action onReshare, Action<string> otherwise)
    {
        if (this == Repost) onRepost();
        else if (this == Reshare) onReshare();
        else otherwise(Value);
    }
}
