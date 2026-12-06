using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Required for live mode; update frequency
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CadenceReportLinksRequest>))]
public sealed class CadenceReportLinksRequest : OpenStringEnum<CadenceReportLinksRequest>
{
    private CadenceReportLinksRequest(string value) : base(value)
    {
    }

    public static readonly CadenceReportLinksRequest Weekly = new("weekly");

    public static readonly CadenceReportLinksRequest Monthly = new("monthly");

    public TResult Match<TResult>(Func<TResult> onWeekly, Func<TResult> onMonthly, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Weekly => onWeekly(),
            _ when this == Monthly => onMonthly(),
            _ => otherwise(Value)
        };

    public void Match(Action onWeekly, Action onMonthly, Action<string> otherwise)
    {
        if (this == Weekly) onWeekly();
        else if (this == Monthly) onMonthly();
        else otherwise(Value);
    }
}
