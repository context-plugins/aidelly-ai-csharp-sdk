using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAidellyPublicPostsApi>))]
public sealed class StatusAidellyPublicPostsApi : OpenStringEnum<StatusAidellyPublicPostsApi>
{
    private StatusAidellyPublicPostsApi(string value) : base(value)
    {
    }

    public static readonly StatusAidellyPublicPostsApi Created = new("created");

    public static readonly StatusAidellyPublicPostsApi Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onCreated, Func<TResult> onFailed, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated, Action onFailed, Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
