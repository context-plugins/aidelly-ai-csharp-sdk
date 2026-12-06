using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Task priority.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PriorityTasksRequestUpdateTask>))]
public sealed class PriorityTasksRequestUpdateTask : OpenStringEnum<PriorityTasksRequestUpdateTask>
{
    private PriorityTasksRequestUpdateTask(string value) : base(value)
    {
    }

    public static readonly PriorityTasksRequestUpdateTask Low = new("low");

    public static readonly PriorityTasksRequestUpdateTask Normal = new("normal");

    public static readonly PriorityTasksRequestUpdateTask High = new("high");

    public static readonly PriorityTasksRequestUpdateTask Urgent = new("urgent");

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
