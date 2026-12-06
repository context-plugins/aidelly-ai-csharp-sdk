using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Schedule frequency
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CadenceAidellyPublicReportsApi>))]
public sealed class CadenceAidellyPublicReportsApi : OpenStringEnum<CadenceAidellyPublicReportsApi>
{
    private CadenceAidellyPublicReportsApi(string value) : base(value)
    {
    }

    public static readonly CadenceAidellyPublicReportsApi Daily = new("daily");

    public static readonly CadenceAidellyPublicReportsApi Weekly = new("weekly");

    public static readonly CadenceAidellyPublicReportsApi Biweekly = new("biweekly");

    public static readonly CadenceAidellyPublicReportsApi Monthly = new("monthly");

    public TResult Match<TResult>(Func<TResult> onDaily,
        Func<TResult> onWeekly,
        Func<TResult> onBiweekly,
        Func<TResult> onMonthly,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Daily => onDaily(),
            _ when this == Weekly => onWeekly(),
            _ when this == Biweekly => onBiweekly(),
            _ when this == Monthly => onMonthly(),
            _ => otherwise(Value)
        };

    public void Match(Action onDaily, Action onWeekly, Action onBiweekly, Action onMonthly, Action<string> otherwise)
    {
        if (this == Daily) onDaily();
        else if (this == Weekly) onWeekly();
        else if (this == Biweekly) onBiweekly();
        else if (this == Monthly) onMonthly();
        else otherwise(Value);
    }
}
