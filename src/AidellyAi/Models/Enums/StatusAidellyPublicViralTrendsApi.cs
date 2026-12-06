using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAidellyPublicViralTrendsApi>))]
public sealed class StatusAidellyPublicViralTrendsApi : OpenStringEnum<StatusAidellyPublicViralTrendsApi>
{
    private StatusAidellyPublicViralTrendsApi(string value) : base(value)
    {
    }

    public static readonly StatusAidellyPublicViralTrendsApi New = new("new");

    public static readonly StatusAidellyPublicViralTrendsApi Saved = new("saved");

    public static readonly StatusAidellyPublicViralTrendsApi Curated = new("curated");

    public static readonly StatusAidellyPublicViralTrendsApi Dismissed = new("dismissed");

    public static readonly StatusAidellyPublicViralTrendsApi Active = new("active");

    public TResult Match<TResult>(Func<TResult> onNew,
        Func<TResult> onSaved,
        Func<TResult> onCurated,
        Func<TResult> onDismissed,
        Func<TResult> onActive,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == New => onNew(),
            _ when this == Saved => onSaved(),
            _ when this == Curated => onCurated(),
            _ when this == Dismissed => onDismissed(),
            _ when this == Active => onActive(),
            _ => otherwise(Value)
        };

    public void Match(Action onNew,
        Action onSaved,
        Action onCurated,
        Action onDismissed,
        Action onActive,
        Action<string> otherwise)
    {
        if (this == New) onNew();
        else if (this == Saved) onSaved();
        else if (this == Curated) onCurated();
        else if (this == Dismissed) onDismissed();
        else if (this == Active) onActive();
        else otherwise(Value);
    }
}
