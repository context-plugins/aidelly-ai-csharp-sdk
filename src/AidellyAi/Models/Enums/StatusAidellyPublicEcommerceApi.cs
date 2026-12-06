using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAidellyPublicEcommerceApi>))]
public sealed class StatusAidellyPublicEcommerceApi : OpenStringEnum<StatusAidellyPublicEcommerceApi>
{
    private StatusAidellyPublicEcommerceApi(string value) : base(value)
    {
    }

    public static readonly StatusAidellyPublicEcommerceApi Active = new("active");

    public static readonly StatusAidellyPublicEcommerceApi Syncing = new("syncing");

    public static readonly StatusAidellyPublicEcommerceApi Errored = new("errored");

    public static readonly StatusAidellyPublicEcommerceApi Disconnected = new("disconnected");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onSyncing,
        Func<TResult> onErrored,
        Func<TResult> onDisconnected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Syncing => onSyncing(),
            _ when this == Errored => onErrored(),
            _ when this == Disconnected => onDisconnected(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onSyncing,
        Action onErrored,
        Action onDisconnected,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Syncing) onSyncing();
        else if (this == Errored) onErrored();
        else if (this == Disconnected) onDisconnected();
        else otherwise(Value);
    }
}
