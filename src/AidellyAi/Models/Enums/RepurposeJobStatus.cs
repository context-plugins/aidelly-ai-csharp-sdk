using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RepurposeJobStatus>))]
public sealed class RepurposeJobStatus : OpenStringEnum<RepurposeJobStatus>
{
    private RepurposeJobStatus(string value) : base(value)
    {
    }

    public static readonly RepurposeJobStatus Pending = new("pending");

    public static readonly RepurposeJobStatus Processing = new("processing");

    public static readonly RepurposeJobStatus Ready = new("ready");

    public static readonly RepurposeJobStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onProcessing,
        Func<TResult> onReady,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Processing => onProcessing(),
            _ when this == Ready => onReady(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onProcessing, Action onReady, Action onFailed, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Processing) onProcessing();
        else if (this == Ready) onReady();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
