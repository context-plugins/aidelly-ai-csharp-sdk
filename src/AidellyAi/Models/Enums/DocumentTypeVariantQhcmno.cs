using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DocumentTypeVariantQhcmno>))]
public sealed class DocumentTypeVariantQhcmno : OpenStringEnum<DocumentTypeVariantQhcmno>
{
    private DocumentTypeVariantQhcmno(string value) : base(value)
    {
    }

    public static readonly DocumentTypeVariantQhcmno BrandGuidelines = new("brand_guidelines");

    public static readonly DocumentTypeVariantQhcmno Logo = new("logo");

    public static readonly DocumentTypeVariantQhcmno Template = new("template");

    public static readonly DocumentTypeVariantQhcmno Presentation = new("presentation");

    public static readonly DocumentTypeVariantQhcmno Report = new("report");

    public static readonly DocumentTypeVariantQhcmno Contract = new("contract");

    public static readonly DocumentTypeVariantQhcmno MediaKit = new("media_kit");

    public static readonly DocumentTypeVariantQhcmno StyleGuide = new("style_guide");

    public static readonly DocumentTypeVariantQhcmno ContentCalendar = new("content_calendar");

    public static readonly DocumentTypeVariantQhcmno Other = new("other");

    public TResult Match<TResult>(Func<TResult> onBrandGuidelines,
        Func<TResult> onLogo,
        Func<TResult> onTemplate,
        Func<TResult> onPresentation,
        Func<TResult> onReport,
        Func<TResult> onContract,
        Func<TResult> onMediaKit,
        Func<TResult> onStyleGuide,
        Func<TResult> onContentCalendar,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BrandGuidelines => onBrandGuidelines(),
            _ when this == Logo => onLogo(),
            _ when this == Template => onTemplate(),
            _ when this == Presentation => onPresentation(),
            _ when this == Report => onReport(),
            _ when this == Contract => onContract(),
            _ when this == MediaKit => onMediaKit(),
            _ when this == StyleGuide => onStyleGuide(),
            _ when this == ContentCalendar => onContentCalendar(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onBrandGuidelines,
        Action onLogo,
        Action onTemplate,
        Action onPresentation,
        Action onReport,
        Action onContract,
        Action onMediaKit,
        Action onStyleGuide,
        Action onContentCalendar,
        Action onOther,
        Action<string> otherwise)
    {
        if (this == BrandGuidelines) onBrandGuidelines();
        else if (this == Logo) onLogo();
        else if (this == Template) onTemplate();
        else if (this == Presentation) onPresentation();
        else if (this == Report) onReport();
        else if (this == Contract) onContract();
        else if (this == MediaKit) onMediaKit();
        else if (this == StyleGuide) onStyleGuide();
        else if (this == ContentCalendar) onContentCalendar();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
