using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Task status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusTasksRequestUpdateTask>))]
public sealed class StatusTasksRequestUpdateTask : OpenStringEnum<StatusTasksRequestUpdateTask>
{
    private StatusTasksRequestUpdateTask(string value) : base(value)
    {
    }

    public static readonly StatusTasksRequestUpdateTask Todo = new("todo");

    public static readonly StatusTasksRequestUpdateTask InProgress = new("in_progress");

    public static readonly StatusTasksRequestUpdateTask Blocked = new("blocked");

    public static readonly StatusTasksRequestUpdateTask Done = new("done");

    public static readonly StatusTasksRequestUpdateTask Canceled = new("canceled");

    public TResult Match<TResult>(Func<TResult> onTodo,
        Func<TResult> onInProgress,
        Func<TResult> onBlocked,
        Func<TResult> onDone,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Todo => onTodo(),
            _ when this == InProgress => onInProgress(),
            _ when this == Blocked => onBlocked(),
            _ when this == Done => onDone(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onTodo,
        Action onInProgress,
        Action onBlocked,
        Action onDone,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Todo) onTodo();
        else if (this == InProgress) onInProgress();
        else if (this == Blocked) onBlocked();
        else if (this == Done) onDone();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
