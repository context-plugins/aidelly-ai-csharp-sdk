using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<MatchType>))]
public sealed class MatchType : OpenStringEnum<MatchType>
{
    private MatchType(string value) : base(value)
    {
    }

    public static readonly MatchType Contains = new("contains");

    public TResult Match<TResult>(Func<TResult> onContains, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Contains => onContains(),
            _ => otherwise(Value)
        };

    public void Match(Action onContains, Action<string> otherwise)
    {
        if (this == Contains) onContains();
        else otherwise(Value);
    }
}
