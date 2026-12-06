using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ContentType>))]
public sealed class ContentType : OpenStringEnum<ContentType>
{
    private ContentType(string value) : base(value)
    {
    }

    public static readonly ContentType ApplicationPdf = new("application/pdf");

    public static readonly ContentType ApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument = new(
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document");

    public static readonly ContentType TextPlain = new("text/plain");

    public static readonly ContentType TextMarkdown = new("text/markdown");

    public TResult Match<TResult>(Func<TResult> onApplicationPdf,
        Func<TResult> onApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument,
        Func<TResult> onTextPlain,
        Func<TResult> onTextMarkdown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ApplicationPdf => onApplicationPdf(),
            _ when this ==
                ApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument => onApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument(),
            _ when this == TextPlain => onTextPlain(),
            _ when this == TextMarkdown => onTextMarkdown(),
            _ => otherwise(Value)
        };

    public void Match(Action onApplicationPdf,
        Action onApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument,
        Action onTextPlain,
        Action onTextMarkdown,
        Action<string> otherwise)
    {
        if (this == ApplicationPdf) onApplicationPdf();
        else if (this ==
            ApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument) onApplicationVndOpenxmlformatsOfficedocumentWordprocessingmlDocument();
        else if (this == TextPlain) onTextPlain();
        else if (this == TextMarkdown) onTextMarkdown();
        else otherwise(Value);
    }
}
