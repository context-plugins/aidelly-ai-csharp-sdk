using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusScheduledPost>))]
public sealed class StatusScheduledPost : OpenStringEnum<StatusScheduledPost>
{
    private StatusScheduledPost(string value) : base(value)
    {
    }

    public static readonly StatusScheduledPost Scheduled = new("scheduled");

    public static readonly StatusScheduledPost Publishing = new("publishing");

    public static readonly StatusScheduledPost Published = new("published");

    public static readonly StatusScheduledPost Failed = new("failed");

    public static readonly StatusScheduledPost Cancelled = new("cancelled");

    public static readonly StatusScheduledPost PendingApproval = new("pending_approval");

    public TResult Match<TResult>(Func<TResult> onScheduled,
        Func<TResult> onPublishing,
        Func<TResult> onPublished,
        Func<TResult> onFailed,
        Func<TResult> onCancelled,
        Func<TResult> onPendingApproval,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scheduled => onScheduled(),
            _ when this == Publishing => onPublishing(),
            _ when this == Published => onPublished(),
            _ when this == Failed => onFailed(),
            _ when this == Cancelled => onCancelled(),
            _ when this == PendingApproval => onPendingApproval(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduled,
        Action onPublishing,
        Action onPublished,
        Action onFailed,
        Action onCancelled,
        Action onPendingApproval,
        Action<string> otherwise)
    {
        if (this == Scheduled) onScheduled();
        else if (this == Publishing) onPublishing();
        else if (this == Published) onPublished();
        else if (this == Failed) onFailed();
        else if (this == Cancelled) onCancelled();
        else if (this == PendingApproval) onPendingApproval();
        else otherwise(Value);
    }
}
