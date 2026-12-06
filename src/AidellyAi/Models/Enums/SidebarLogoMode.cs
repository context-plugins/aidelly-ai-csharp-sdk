using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Sidebar rendering mode for logo.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SidebarLogoMode>))]
public sealed class SidebarLogoMode : OpenStringEnum<SidebarLogoMode>
{
    private SidebarLogoMode(string value) : base(value)
    {
    }

    public static readonly SidebarLogoMode MarkText = new("mark_text");

    public static readonly SidebarLogoMode FullLogo = new("full_logo");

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
