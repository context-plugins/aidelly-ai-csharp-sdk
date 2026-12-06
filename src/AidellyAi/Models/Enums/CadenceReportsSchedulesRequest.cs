using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CadenceReportsSchedulesRequest>))]
public sealed class CadenceReportsSchedulesRequest : OpenStringEnum<CadenceReportsSchedulesRequest>
{
    private CadenceReportsSchedulesRequest(string value) : base(value)
    {
    }

    public static readonly CadenceReportsSchedulesRequest Daily = new("daily");

    public static readonly CadenceReportsSchedulesRequest Weekly = new("weekly");

    public static readonly CadenceReportsSchedulesRequest Biweekly = new("biweekly");

    public static readonly CadenceReportsSchedulesRequest Monthly = new("monthly");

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
