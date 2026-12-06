using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Stage>))]
public sealed class Stage : OpenStringEnum<Stage>
{
    private Stage(string value) : base(value)
    {
    }

    public static readonly Stage New = new("new");

    public static readonly Stage Engaged = new("engaged");

    public static readonly Stage Qualifying = new("qualifying");

    public static readonly Stage Qualified = new("qualified");

    public static readonly Stage Disqualified = new("disqualified");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onEngaged,
        Func<TResult> onQualifying,
        Func<TResult> onQualified,
        Func<TResult> onDisqualified,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == Engaged => onEngaged(),
            _ when this == Qualifying => onQualifying(),
            _ when this == Qualified => onQualified(),
            _ when this == Disqualified => onDisqualified(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew,
        Action onEngaged,
        Action onQualifying,
        Action onQualified,
        Action onDisqualified,
        Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == Engaged) onEngaged();
        else if (this == Qualifying) onQualifying();
        else if (this == Qualified) onQualified();
        else if (this == Disqualified) onDisqualified();
        else otherwise(Value);
    }
}
