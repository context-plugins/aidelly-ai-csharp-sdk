using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PlatformAidellyPublicCreatorsApi>))]
public sealed class PlatformAidellyPublicCreatorsApi : OpenStringEnum<PlatformAidellyPublicCreatorsApi>
{
    private PlatformAidellyPublicCreatorsApi(string value) : base(value)
    {
    }

    public static readonly PlatformAidellyPublicCreatorsApi X = new("x");

    public static readonly PlatformAidellyPublicCreatorsApi Youtube = new("youtube");

    public static readonly PlatformAidellyPublicCreatorsApi Threads = new("threads");

    public static readonly PlatformAidellyPublicCreatorsApi Bluesky = new("bluesky");

    public static readonly PlatformAidellyPublicCreatorsApi Pinterest = new("pinterest");

    public TResult Match<TResult>(Func<TResult> onX,
        Func<TResult> onYoutube,
        Func<TResult> onThreads,
        Func<TResult> onBluesky,
        Func<TResult> onPinterest,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == X => onX(),
            _ when this == Youtube => onYoutube(),
            _ when this == Threads => onThreads(),
            _ when this == Bluesky => onBluesky(),
            _ when this == Pinterest => onPinterest(),
            _ => otherwise(Value)
        };

    public void Match(Action onX,
        Action onYoutube,
        Action onThreads,
        Action onBluesky,
        Action onPinterest,
        Action<string> otherwise)
    {
        if (this == X) onX();
        else if (this == Youtube) onYoutube();
        else if (this == Threads) onThreads();
        else if (this == Bluesky) onBluesky();
        else if (this == Pinterest) onPinterest();
        else otherwise(Value);
    }
}
