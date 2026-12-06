using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Text/icon color on brand-colored buttons. 'auto' derives from luminance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ButtonTextColorWhiteLabelRequest>))]
public sealed class ButtonTextColorWhiteLabelRequest : OpenStringEnum<ButtonTextColorWhiteLabelRequest>
{
    private ButtonTextColorWhiteLabelRequest(string value) : base(value)
    {
    }

    public static readonly ButtonTextColorWhiteLabelRequest Auto = new("auto");

    public static readonly ButtonTextColorWhiteLabelRequest Light = new("light");

    public static readonly ButtonTextColorWhiteLabelRequest Dark = new("dark");

    public TResult Match<TResult>(Func<TResult> onAuto,
        Func<TResult> onLight,
        Func<TResult> onDark,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Auto => onAuto(),
            _ when this == Light => onLight(),
            _ when this == Dark => onDark(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuto, Action onLight, Action onDark, Action<string> otherwise)
    {
        if (this == Auto) onAuto();
        else if (this == Light) onLight();
        else if (this == Dark) onDark();
        else otherwise(Value);
    }
}
