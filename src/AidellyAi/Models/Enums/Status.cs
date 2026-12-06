using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Active = new("active");

    public static readonly Status Pending = new("pending");

    public static readonly Status Archived = new("archived");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onPending,
        Func<TResult> onArchived,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Pending => onPending(),
            _ when this == Archived => onArchived(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onPending, Action onArchived, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Pending) onPending();
        else if (this == Archived) onArchived();
        else otherwise(Value);
    }
}
