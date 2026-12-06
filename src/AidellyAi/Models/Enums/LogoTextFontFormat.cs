using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Font file format.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogoTextFontFormat>))]
public sealed class LogoTextFontFormat : OpenStringEnum<LogoTextFontFormat>
{
    private LogoTextFontFormat(string value) : base(value)
    {
    }

    public static readonly LogoTextFontFormat Woff2 = new("woff2");

    public static readonly LogoTextFontFormat Woff = new("woff");

    public static readonly LogoTextFontFormat Ttf = new("ttf");

    public static readonly LogoTextFontFormat Otf = new("otf");

    public TResult Match<TResult>(Func<TResult> onWoff2,
        Func<TResult> onWoff,
        Func<TResult> onTtf,
        Func<TResult> onOtf,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Woff2 => onWoff2(),
            _ when this == Woff => onWoff(),
            _ when this == Ttf => onTtf(),
            _ when this == Otf => onOtf(),
            _ => otherwise(Value)
        };

    public void Match(Action onWoff2, Action onWoff, Action onTtf, Action onOtf, Action<string> otherwise)
    {
        if (this == Woff2) onWoff2();
        else if (this == Woff) onWoff();
        else if (this == Ttf) onTtf();
        else if (this == Otf) onOtf();
        else otherwise(Value);
    }
}
