using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Optional granularity for daily metrics breakdown
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Granularity>))]
public sealed class Granularity : OpenStringEnum<Granularity>
{
    private Granularity(string value) : base(value)
    {
    }

    public static readonly Granularity Daily = new("daily");

    public TResult Match<TResult>(Func<TResult> onDaily, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Daily => onDaily(),
            _ => otherwise(Value)
        };

    public void Match(Action onDaily, Action<string> otherwise)
    {
        if (this == Daily) onDaily();
        else otherwise(Value);
    }
}
