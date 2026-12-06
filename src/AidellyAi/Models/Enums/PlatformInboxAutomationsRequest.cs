using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Optional. Checked against the selected account rather than stored directly.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlatformInboxAutomationsRequest>))]
public sealed class PlatformInboxAutomationsRequest : OpenStringEnum<PlatformInboxAutomationsRequest>
{
    private PlatformInboxAutomationsRequest(string value) : base(value)
    {
    }

    public static readonly PlatformInboxAutomationsRequest Instagram = new("instagram");

    public static readonly PlatformInboxAutomationsRequest Facebook = new("facebook");

    public TResult Match<TResult>(Func<TResult> onInstagram,
        Func<TResult> onFacebook,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Instagram => onInstagram(),
            _ when this == Facebook => onFacebook(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstagram, Action onFacebook, Action<string> otherwise)
    {
        if (this == Instagram) onInstagram();
        else if (this == Facebook) onFacebook();
        else otherwise(Value);
    }
}
