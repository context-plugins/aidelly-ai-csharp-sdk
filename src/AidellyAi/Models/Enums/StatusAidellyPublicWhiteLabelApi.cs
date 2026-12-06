using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Domain verification status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAidellyPublicWhiteLabelApi>))]
public sealed class StatusAidellyPublicWhiteLabelApi : OpenStringEnum<StatusAidellyPublicWhiteLabelApi>
{
    private StatusAidellyPublicWhiteLabelApi(string value) : base(value)
    {
    }

    public static readonly StatusAidellyPublicWhiteLabelApi PendingDns = new("pending_dns");

    public static readonly StatusAidellyPublicWhiteLabelApi Verifying = new("verifying");

    public static readonly StatusAidellyPublicWhiteLabelApi Verified = new("verified");

    public static readonly StatusAidellyPublicWhiteLabelApi Live = new("live");

    public static readonly StatusAidellyPublicWhiteLabelApi Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPendingDns,
        Func<TResult> onVerifying,
        Func<TResult> onVerified,
        Func<TResult> onLive,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingDns => onPendingDns(),
            _ when this == Verifying => onVerifying(),
            _ when this == Verified => onVerified(),
            _ when this == Live => onLive(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingDns,
        Action onVerifying,
        Action onVerified,
        Action onLive,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == PendingDns) onPendingDns();
        else if (this == Verifying) onVerifying();
        else if (this == Verified) onVerified();
        else if (this == Live) onLive();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
