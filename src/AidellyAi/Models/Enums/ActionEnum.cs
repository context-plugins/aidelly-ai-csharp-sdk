using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Action to perform.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionEnum>))]
public sealed class ActionEnum : OpenStringEnum<ActionEnum>
{
    private ActionEnum(string value) : base(value)
    {
    }

    public static readonly ActionEnum View = new("view");

    public static readonly ActionEnum Dismiss = new("dismiss");

    public static readonly ActionEnum ActUpon = new("act_upon");

    public TResult Match<TResult>(Func<TResult> onView,
        Func<TResult> onDismiss,
        Func<TResult> onActUpon,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == View => onView(),
            _ when this == Dismiss => onDismiss(),
            _ when this == ActUpon => onActUpon(),
            _ => otherwise(Value)
        };

    public void Match(Action onView, Action onDismiss, Action onActUpon, Action<string> otherwise)
    {
        if (this == View) onView();
        else if (this == Dismiss) onDismiss();
        else if (this == ActUpon) onActUpon();
        else otherwise(Value);
    }
}
