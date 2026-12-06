using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Text extraction status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusListBrainDocuments>))]
public sealed class StatusListBrainDocuments : OpenStringEnum<StatusListBrainDocuments>
{
    private StatusListBrainDocuments(string value) : base(value)
    {
    }

    public static readonly StatusListBrainDocuments Pending = new("pending");

    public static readonly StatusListBrainDocuments Processing = new("processing");

    public static readonly StatusListBrainDocuments Completed = new("completed");

    public static readonly StatusListBrainDocuments Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onProcessing,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Processing => onProcessing(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onProcessing,
        Action onCompleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Processing) onProcessing();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
