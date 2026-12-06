using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EmailDelivery>))]
public sealed class EmailDelivery : OpenStringEnum<EmailDelivery>
{
    private EmailDelivery(string value) : base(value)
    {
    }

    public static readonly EmailDelivery Queued = new("queued");

    public static readonly EmailDelivery Skipped = new("skipped");

    public TResult Match<TResult>(Func<TResult> onQueued, Func<TResult> onSkipped, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Skipped => onSkipped(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued, Action onSkipped, Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Skipped) onSkipped();
        else otherwise(Value);
    }
}
