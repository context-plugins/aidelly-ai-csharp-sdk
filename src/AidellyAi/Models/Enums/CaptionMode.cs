using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CaptionMode>))]
public sealed class CaptionMode : OpenStringEnum<CaptionMode>
{
    private CaptionMode(string value) : base(value)
    {
    }

    public static readonly CaptionMode Inherit = new("inherit");

    public static readonly CaptionMode CustomTemplate = new("custom_template");

    public TResult Match<TResult>(Func<TResult> onInherit,
        Func<TResult> onCustomTemplate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inherit => onInherit(),
            _ when this == CustomTemplate => onCustomTemplate(),
            _ => otherwise(Value)
        };

    public void Match(Action onInherit, Action onCustomTemplate, Action<string> otherwise)
    {
        if (this == Inherit) onInherit();
        else if (this == CustomTemplate) onCustomTemplate();
        else otherwise(Value);
    }
}
