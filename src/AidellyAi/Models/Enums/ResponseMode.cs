using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ResponseMode>))]
public sealed class ResponseMode : OpenStringEnum<ResponseMode>
{
    private ResponseMode(string value) : base(value)
    {
    }

    public static readonly ResponseMode Template = new("template");

    public static readonly ResponseMode Ai = new("ai");

    public TResult Match<TResult>(Func<TResult> onTemplate, Func<TResult> onAi, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Template => onTemplate(),
            _ when this == Ai => onAi(),
            _ => otherwise(Value)
        };

    public void Match(Action onTemplate, Action onAi, Action<string> otherwise)
    {
        if (this == Template) onTemplate();
        else if (this == Ai) onAi();
        else otherwise(Value);
    }
}
