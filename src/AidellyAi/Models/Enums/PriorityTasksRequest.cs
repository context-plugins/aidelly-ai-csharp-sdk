using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Task priority (default "normal").
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PriorityTasksRequest>))]
public sealed class PriorityTasksRequest : OpenStringEnum<PriorityTasksRequest>
{
    private PriorityTasksRequest(string value) : base(value)
    {
    }

    public static readonly PriorityTasksRequest Low = new("low");

    public static readonly PriorityTasksRequest Normal = new("normal");

    public static readonly PriorityTasksRequest High = new("high");

    public static readonly PriorityTasksRequest Urgent = new("urgent");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onNormal,
        Func<TResult> onHigh,
        Func<TResult> onUrgent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == Normal => onNormal(),
            _ when this == High => onHigh(),
            _ when this == Urgent => onUrgent(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow, Action onNormal, Action onHigh, Action onUrgent, Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == Normal) onNormal();
        else if (this == High) onHigh();
        else if (this == Urgent) onUrgent();
        else otherwise(Value);
    }
}
