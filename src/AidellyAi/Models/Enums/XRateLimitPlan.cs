using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XRateLimitPlan>))]
public sealed class XRateLimitPlan : OpenStringEnum<XRateLimitPlan>
{
    private XRateLimitPlan(string value) : base(value)
    {
    }

    public static readonly XRateLimitPlan Launch = new("launch");

    public static readonly XRateLimitPlan Scale = new("scale");

    public static readonly XRateLimitPlan Agency = new("agency");

    public static readonly XRateLimitPlan Fallback = new("fallback");

    public TResult Match<TResult>(Func<TResult> onLaunch,
        Func<TResult> onScale,
        Func<TResult> onAgency,
        Func<TResult> onFallback,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Launch => onLaunch(),
            _ when this == Scale => onScale(),
            _ when this == Agency => onAgency(),
            _ when this == Fallback => onFallback(),
            _ => otherwise(Value)
        };

    public void Match(Action onLaunch, Action onScale, Action onAgency, Action onFallback, Action<string> otherwise)
    {
        if (this == Launch) onLaunch();
        else if (this == Scale) onScale();
        else if (this == Agency) onAgency();
        else if (this == Fallback) onFallback();
        else otherwise(Value);
    }
}
