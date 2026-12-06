using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Minutes to wait after the main publish before posting the
/// comment. Fully honored on scheduled posts (Inngest sleep);
/// best-effort on immediate publishes.
/// </summary>
[JsonConverter(typeof(IntEnumConverter<DelayMinutes>))]
public sealed class DelayMinutes : OpenIntEnum<DelayMinutes>
{
    private DelayMinutes(long value) : base(value)
    {
    }

    public static readonly DelayMinutes Value0 = new(0L);

    public static readonly DelayMinutes Value5 = new(5L);

    public static readonly DelayMinutes Value30 = new(30L);

    public static readonly DelayMinutes Value60 = new(60L);

    public static readonly DelayMinutes Value360 = new(360L);

    public static readonly DelayMinutes Value1440 = new(1440L);

    public TResult Match<TResult>(Func<TResult> onValue0,
        Func<TResult> onValue5,
        Func<TResult> onValue30,
        Func<TResult> onValue60,
        Func<TResult> onValue360,
        Func<TResult> onValue1440,
        Func<long, TResult> otherwise) =>
        this switch
        {
            _ when this == Value0 => onValue0(),
            _ when this == Value5 => onValue5(),
            _ when this == Value30 => onValue30(),
            _ when this == Value60 => onValue60(),
            _ when this == Value360 => onValue360(),
            _ when this == Value1440 => onValue1440(),
            _ => otherwise(Value)
        };

    public void Match(Action onValue0,
        Action onValue5,
        Action onValue30,
        Action onValue60,
        Action onValue360,
        Action onValue1440,
        Action<long> otherwise)
    {
        if (this == Value0) onValue0();
        else if (this == Value5) onValue5();
        else if (this == Value30) onValue30();
        else if (this == Value60) onValue60();
        else if (this == Value360) onValue360();
        else if (this == Value1440) onValue1440();
        else otherwise(Value);
    }
}
