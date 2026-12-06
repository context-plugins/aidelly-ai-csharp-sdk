using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EventType>))]
public sealed class EventType : OpenStringEnum<EventType>
{
    private EventType(string value) : base(value)
    {
    }

    public static readonly EventType Submitted = new("submitted");

    public static readonly EventType Approved = new("approved");

    public static readonly EventType Rejected = new("rejected");

    public static readonly EventType ReturnedToDraft = new("returned_to_draft");

    public static readonly EventType Commented = new("commented");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onApproved,
        Func<TResult> onRejected,
        Func<TResult> onReturnedToDraft,
        Func<TResult> onCommented,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Approved => onApproved(),
            _ when this == Rejected => onRejected(),
            _ when this == ReturnedToDraft => onReturnedToDraft(),
            _ when this == Commented => onCommented(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onApproved,
        Action onRejected,
        Action onReturnedToDraft,
        Action onCommented,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Approved) onApproved();
        else if (this == Rejected) onRejected();
        else if (this == ReturnedToDraft) onReturnedToDraft();
        else if (this == Commented) onCommented();
        else otherwise(Value);
    }
}
