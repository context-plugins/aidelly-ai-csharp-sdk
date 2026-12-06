using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ModeAidellyPublicReportLinksApi>))]
public sealed class ModeAidellyPublicReportLinksApi : OpenStringEnum<ModeAidellyPublicReportLinksApi>
{
    private ModeAidellyPublicReportLinksApi(string value) : base(value)
    {
    }

    public static readonly ModeAidellyPublicReportLinksApi Snapshot = new("snapshot");

    public static readonly ModeAidellyPublicReportLinksApi Live = new("live");

    public TResult Match<TResult>(Func<TResult> onSnapshot, Func<TResult> onLive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Snapshot => onSnapshot(),
            _ when this == Live => onLive(),
            _ => otherwise(Value)
        };

    public void Match(Action onSnapshot, Action onLive, Action<string> otherwise)
    {
        if (this == Snapshot) onSnapshot();
        else if (this == Live) onLive();
        else otherwise(Value);
    }
}
