using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Optional. Derived from the selected account when omitted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlatformAidellyPublicInboxApi>))]
public sealed class PlatformAidellyPublicInboxApi : OpenStringEnum<PlatformAidellyPublicInboxApi>
{
    private PlatformAidellyPublicInboxApi(string value) : base(value)
    {
    }

    public static readonly PlatformAidellyPublicInboxApi Instagram = new("instagram");

    public static readonly PlatformAidellyPublicInboxApi Facebook = new("facebook");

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
