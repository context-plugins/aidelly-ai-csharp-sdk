using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TriggerEvent>))]
public sealed class TriggerEvent : OpenStringEnum<TriggerEvent>
{
    private TriggerEvent(string value) : base(value)
    {
    }

    public static readonly TriggerEvent Comment = new("comment");

    public static readonly TriggerEvent Dm = new("dm");

    public TResult Match<TResult>(Func<TResult> onComment, Func<TResult> onDm, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comment => onComment(),
            _ when this == Dm => onDm(),
            _ => otherwise(Value)
        };

    public void Match(Action onComment, Action onDm, Action<string> otherwise)
    {
        if (this == Comment) onComment();
        else if (this == Dm) onDm();
        else otherwise(Value);
    }
}
