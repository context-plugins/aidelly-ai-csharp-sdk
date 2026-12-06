using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Generation status (API-created reports are ready)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAidellyPublicReportsApi>))]
public sealed class StatusAidellyPublicReportsApi : OpenStringEnum<StatusAidellyPublicReportsApi>
{
    private StatusAidellyPublicReportsApi(string value) : base(value)
    {
    }

    public static readonly StatusAidellyPublicReportsApi Draft = new("draft");

    public static readonly StatusAidellyPublicReportsApi Queued = new("queued");

    public static readonly StatusAidellyPublicReportsApi Generating = new("generating");

    public static readonly StatusAidellyPublicReportsApi Ready = new("ready");

    public static readonly StatusAidellyPublicReportsApi Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onDraft,
        Func<TResult> onQueued,
        Func<TResult> onGenerating,
        Func<TResult> onReady,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Queued => onQueued(),
            _ when this == Generating => onGenerating(),
            _ when this == Ready => onReady(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft,
        Action onQueued,
        Action onGenerating,
        Action onReady,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Queued) onQueued();
        else if (this == Generating) onGenerating();
        else if (this == Ready) onReady();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
