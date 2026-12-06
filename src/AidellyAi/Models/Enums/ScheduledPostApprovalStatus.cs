using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ScheduledPostApprovalStatus>))]
public sealed class ScheduledPostApprovalStatus : OpenStringEnum<ScheduledPostApprovalStatus>
{
    private ScheduledPostApprovalStatus(string value) : base(value)
    {
    }

    public static readonly ScheduledPostApprovalStatus Pending = new("pending");

    public static readonly ScheduledPostApprovalStatus Approved = new("approved");

    public static readonly ScheduledPostApprovalStatus Rejected = new("rejected");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onApproved,
        Func<TResult> onRejected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Approved => onApproved(),
            _ when this == Rejected => onRejected(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onApproved, Action onRejected, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Approved) onApproved();
        else if (this == Rejected) onRejected();
        else otherwise(Value);
    }
}
