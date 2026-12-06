using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAidellyPublicWebhooksApi>))]
public sealed class StatusAidellyPublicWebhooksApi : OpenStringEnum<StatusAidellyPublicWebhooksApi>
{
    private StatusAidellyPublicWebhooksApi(string value) : base(value)
    {
    }

    public static readonly StatusAidellyPublicWebhooksApi Pending = new("pending");

    public static readonly StatusAidellyPublicWebhooksApi Delivered = new("delivered");

    public static readonly StatusAidellyPublicWebhooksApi Failed = new("failed");

    public static readonly StatusAidellyPublicWebhooksApi DeadLetter = new("dead_letter");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onDelivered,
        Func<TResult> onFailed,
        Func<TResult> onDeadLetter,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Delivered => onDelivered(),
            _ when this == Failed => onFailed(),
            _ when this == DeadLetter => onDeadLetter(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onDelivered,
        Action onFailed,
        Action onDeadLetter,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Delivered) onDelivered();
        else if (this == Failed) onFailed();
        else if (this == DeadLetter) onDeadLetter();
        else otherwise(Value);
    }
}
