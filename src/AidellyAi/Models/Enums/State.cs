using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Queued = new("queued");

    public static readonly State Scheduled = new("scheduled");

    public static readonly State PendingApproval = new("pending_approval");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onScheduled,
        Func<TResult> onPendingApproval,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Scheduled => onScheduled(),
            _ when this == PendingApproval => onPendingApproval(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued, Action onScheduled, Action onPendingApproval, Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Scheduled) onScheduled();
        else if (this == PendingApproval) onPendingApproval();
        else otherwise(Value);
    }
}
