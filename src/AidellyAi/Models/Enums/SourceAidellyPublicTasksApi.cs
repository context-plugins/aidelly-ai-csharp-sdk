using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SourceAidellyPublicTasksApi>))]
public sealed class SourceAidellyPublicTasksApi : OpenStringEnum<SourceAidellyPublicTasksApi>
{
    private SourceAidellyPublicTasksApi(string value) : base(value)
    {
    }

    public static readonly SourceAidellyPublicTasksApi Manual = new("manual");

    public static readonly SourceAidellyPublicTasksApi Suggestion = new("suggestion");

    public static readonly SourceAidellyPublicTasksApi Recurring = new("recurring");

    public TResult Match<TResult>(Func<TResult> onManual,
        Func<TResult> onSuggestion,
        Func<TResult> onRecurring,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Manual => onManual(),
            _ when this == Suggestion => onSuggestion(),
            _ when this == Recurring => onRecurring(),
            _ => otherwise(Value)
        };

    public void Match(Action onManual, Action onSuggestion, Action onRecurring, Action<string> otherwise)
    {
        if (this == Manual) onManual();
        else if (this == Suggestion) onSuggestion();
        else if (this == Recurring) onRecurring();
        else otherwise(Value);
    }
}
