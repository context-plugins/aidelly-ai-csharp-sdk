using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Mode>))]
public sealed class Mode : OpenStringEnum<Mode>
{
    private Mode(string value) : base(value)
    {
    }

    public static readonly Mode Immediate = new("immediate");

    public static readonly Mode Scheduled = new("scheduled");

    public static readonly Mode PendingApproval = new("pending_approval");

    public TResult Match<TResult>(Func<TResult> onImmediate,
        Func<TResult> onScheduled,
        Func<TResult> onPendingApproval,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Immediate => onImmediate(),
            _ when this == Scheduled => onScheduled(),
            _ when this == PendingApproval => onPendingApproval(),
            _ => otherwise(Value)
        };

    public void Match(Action onImmediate, Action onScheduled, Action onPendingApproval, Action<string> otherwise)
    {
        if (this == Immediate) onImmediate();
        else if (this == Scheduled) onScheduled();
        else if (this == PendingApproval) onPendingApproval();
        else otherwise(Value);
    }
}
