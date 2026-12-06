using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Sidebar rendering mode — square mark+text or full logo image.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SidebarLogoModeWhiteLabelRequest>))]
public sealed class SidebarLogoModeWhiteLabelRequest : OpenStringEnum<SidebarLogoModeWhiteLabelRequest>
{
    private SidebarLogoModeWhiteLabelRequest(string value) : base(value)
    {
    }

    public static readonly SidebarLogoModeWhiteLabelRequest MarkText = new("mark_text");

    public static readonly SidebarLogoModeWhiteLabelRequest FullLogo = new("full_logo");

    public TResult Match<TResult>(Func<TResult> onMarkText,
        Func<TResult> onFullLogo,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MarkText => onMarkText(),
            _ when this == FullLogo => onFullLogo(),
            _ => otherwise(Value)
        };

    public void Match(Action onMarkText, Action onFullLogo, Action<string> otherwise)
    {
        if (this == MarkText) onMarkText();
        else if (this == FullLogo) onFullLogo();
        else otherwise(Value);
    }
}
