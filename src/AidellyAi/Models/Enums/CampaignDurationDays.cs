using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(IntEnumConverter<CampaignDurationDays>))]
public sealed class CampaignDurationDays : OpenIntEnum<CampaignDurationDays>
{
    private CampaignDurationDays(long value) : base(value)
    {
    }

    public static readonly CampaignDurationDays Value7 = new(7L);

    public static readonly CampaignDurationDays Value14 = new(14L);

    public static readonly CampaignDurationDays Value21 = new(21L);

    public static readonly CampaignDurationDays Value30 = new(30L);

    public TResult Match<TResult>(Func<TResult> onValue7,
        Func<TResult> onValue14,
        Func<TResult> onValue21,
        Func<TResult> onValue30,
        Func<long, TResult> otherwise) =>
        this switch
        {
            _ when this == Value7 => onValue7(),
            _ when this == Value14 => onValue14(),
            _ when this == Value21 => onValue21(),
            _ when this == Value30 => onValue30(),
            _ => otherwise(Value)
        };

    public void Match(Action onValue7, Action onValue14, Action onValue21, Action onValue30, Action<long> otherwise)
    {
        if (this == Value7) onValue7();
        else if (this == Value14) onValue14();
        else if (this == Value21) onValue21();
        else if (this == Value30) onValue30();
        else otherwise(Value);
    }
}
