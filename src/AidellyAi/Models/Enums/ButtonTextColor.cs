using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Text/icon color override for brand-colored buttons.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ButtonTextColor>))]
public sealed class ButtonTextColor : OpenStringEnum<ButtonTextColor>
{
    private ButtonTextColor(string value) : base(value)
    {
    }

    public static readonly ButtonTextColor Auto = new("auto");

    public static readonly ButtonTextColor Light = new("light");

    public static readonly ButtonTextColor Dark = new("dark");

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
