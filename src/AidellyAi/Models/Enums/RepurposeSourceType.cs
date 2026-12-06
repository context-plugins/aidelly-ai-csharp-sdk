using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RepurposeSourceType>))]
public sealed class RepurposeSourceType : OpenStringEnum<RepurposeSourceType>
{
    private RepurposeSourceType(string value) : base(value)
    {
    }

    public static readonly RepurposeSourceType Url = new("url");

    public static readonly RepurposeSourceType Youtube = new("youtube");

    public static readonly RepurposeSourceType Pdf = new("pdf");

    public static readonly RepurposeSourceType AidellyDraft = new("aidelly_draft");

    public static readonly RepurposeSourceType AidellyScheduled = new("aidelly_scheduled");

    public static readonly RepurposeSourceType RawText = new("raw_text");

    public TResult Match<TResult>(Func<TResult> onUrl,
        Func<TResult> onYoutube,
        Func<TResult> onPdf,
        Func<TResult> onAidellyDraft,
        Func<TResult> onAidellyScheduled,
        Func<TResult> onRawText,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Url => onUrl(),
            _ when this == Youtube => onYoutube(),
            _ when this == Pdf => onPdf(),
            _ when this == AidellyDraft => onAidellyDraft(),
            _ when this == AidellyScheduled => onAidellyScheduled(),
            _ when this == RawText => onRawText(),
            _ => otherwise(Value)
        };

    public void Match(Action onUrl,
        Action onYoutube,
        Action onPdf,
        Action onAidellyDraft,
        Action onAidellyScheduled,
        Action onRawText,
        Action<string> otherwise)
    {
        if (this == Url) onUrl();
        else if (this == Youtube) onYoutube();
        else if (this == Pdf) onPdf();
        else if (this == AidellyDraft) onAidellyDraft();
        else if (this == AidellyScheduled) onAidellyScheduled();
        else if (this == RawText) onRawText();
        else otherwise(Value);
    }
}
