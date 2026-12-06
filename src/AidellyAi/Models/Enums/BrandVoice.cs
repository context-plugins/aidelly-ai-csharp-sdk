using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BrandVoice>))]
public sealed class BrandVoice : OpenStringEnum<BrandVoice>
{
    private BrandVoice(string value) : base(value)
    {
    }

    public static readonly BrandVoice Professional = new("professional");

    public static readonly BrandVoice Friendly = new("friendly");

    public static readonly BrandVoice Casual = new("casual");

    public static readonly BrandVoice Authoritative = new("authoritative");

    public static readonly BrandVoice Playful = new("playful");

    public TResult Match<TResult>(Func<TResult> onProfessional,
        Func<TResult> onFriendly,
        Func<TResult> onCasual,
        Func<TResult> onAuthoritative,
        Func<TResult> onPlayful,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Professional => onProfessional(),
            _ when this == Friendly => onFriendly(),
            _ when this == Casual => onCasual(),
            _ when this == Authoritative => onAuthoritative(),
            _ when this == Playful => onPlayful(),
            _ => otherwise(Value)
        };

    public void Match(Action onProfessional,
        Action onFriendly,
        Action onCasual,
        Action onAuthoritative,
        Action onPlayful,
        Action<string> otherwise)
    {
        if (this == Professional) onProfessional();
        else if (this == Friendly) onFriendly();
        else if (this == Casual) onCasual();
        else if (this == Authoritative) onAuthoritative();
        else if (this == Playful) onPlayful();
        else otherwise(Value);
    }
}
