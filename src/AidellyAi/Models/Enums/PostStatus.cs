using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PostStatus>))]
public sealed class PostStatus : OpenStringEnum<PostStatus>
{
    private PostStatus(string value) : base(value)
    {
    }

    public static readonly PostStatus Scheduled = new("scheduled");

    public static readonly PostStatus Pending = new("pending");

    public static readonly PostStatus Processing = new("processing");

    public static readonly PostStatus Retry = new("retry");

    public static readonly PostStatus Completed = new("completed");

    public static readonly PostStatus Failed = new("failed");

    public static readonly PostStatus Canceled = new("canceled");

    public TResult Match<TResult>(Func<TResult> onScheduled,
        Func<TResult> onPending,
        Func<TResult> onProcessing,
        Func<TResult> onRetry,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scheduled => onScheduled(),
            _ when this == Pending => onPending(),
            _ when this == Processing => onProcessing(),
            _ when this == Retry => onRetry(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduled,
        Action onPending,
        Action onProcessing,
        Action onRetry,
        Action onCompleted,
        Action onFailed,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == Scheduled) onScheduled();
        else if (this == Pending) onPending();
        else if (this == Processing) onProcessing();
        else if (this == Retry) onRetry();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
