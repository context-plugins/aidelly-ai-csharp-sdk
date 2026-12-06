using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusAidellyPublicScheduledPostsApi>))]
public sealed class StatusAidellyPublicScheduledPostsApi : OpenStringEnum<StatusAidellyPublicScheduledPostsApi>
{
    private StatusAidellyPublicScheduledPostsApi(string value) : base(value)
    {
    }

    public static readonly StatusAidellyPublicScheduledPostsApi Canceled = new("canceled");

    public TResult Match<TResult>(Func<TResult> onCanceled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onCanceled, Action<string> otherwise)
    {
        if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
