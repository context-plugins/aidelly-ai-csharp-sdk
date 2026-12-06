using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Core.Validation;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record WhiteLabelConfig
{
    /// <summary>
    /// Agency brand name displayed to white-label clients.
    /// </summary>
    [JsonPropertyName("brand_name")]
    public required string BrandName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Hex color for primary brand elements.
    /// </summary>
    [JsonPropertyName("primary_color")]
    [RegularExpression("^#[0-9A-Fa-f]{6}$")]
    public required string PrimaryColor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Text/icon color override for brand-colored buttons.
    /// </summary>
    [JsonPropertyName("button_text_color")]
    public required ButtonTextColor ButtonTextColor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Light-mode square logo URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logo_url")]
    [Format(FormatKind.Uri)]
    public string? LogoUrl { get; init; }

    /// <summary>
    /// Dark-mode square logo URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dark_logo_url")]
    [Format(FormatKind.Uri)]
    public string? DarkLogoUrl { get; init; }

    /// <summary>
    /// Sidebar rendering mode for logo.
    /// </summary>
    [JsonPropertyName("sidebar_logo_mode")]
    public required SidebarLogoMode SidebarLogoMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Light-mode full sidebar logo URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sidebar_full_logo_url")]
    [Format(FormatKind.Uri)]
    public string? SidebarFullLogoUrl { get; init; }

    /// <summary>
    /// Dark-mode full sidebar logo URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sidebar_dark_full_logo_url")]
    [Format(FormatKind.Uri)]
    public string? SidebarDarkFullLogoUrl { get; init; }

    /// <summary>
    /// Custom font URL for logo text (mark_text mode).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logo_text_font_url")]
    [Format(FormatKind.Uri)]
    public string? LogoTextFontUrl { get; init; }

    /// <summary>
    /// Font family name for logo text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logo_text_font_family")]
    public string? LogoTextFontFamily { get; init; }

    /// <summary>
    /// Font file format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logo_text_font_format")]
    public LogoTextFontFormat? LogoTextFontFormat { get; init; }

    /// <summary>
    /// Internal storage path for uploaded font.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logo_text_font_storage_path")]
    public string? LogoTextFontStoragePath { get; init; }

    /// <summary>
    /// ISO timestamp when font license was attested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logo_text_font_license_attested_at")]
    public string? LogoTextFontLicenseAttestedAt { get; init; }

    /// <summary>
    /// Favicon URL for branded pages.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("favicon_url")]
    [Format(FormatKind.Uri)]
    public string? FaviconUrl { get; init; }

    /// <summary>
    /// Open Graph image for social shares.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("og_image_url")]
    [Format(FormatKind.Uri)]
    public string? OgImageUrl { get; init; }

    /// <summary>
    /// Agency support/help page URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("support_url")]
    [Format(FormatKind.Uri)]
    public string? SupportUrl { get; init; }

    /// <summary>
    /// In-app help menu link URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("help_menu_url")]
    [Format(FormatKind.Uri)]
    public string? HelpMenuUrl { get; init; }

    /// <summary>
    /// Privacy policy URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privacy_policy_url")]
    [Format(FormatKind.Uri)]
    public string? PrivacyPolicyUrl { get; init; }

    /// <summary>
    /// Terms of service URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terms_of_service_url")]
    [Format(FormatKind.Uri)]
    public string? TermsOfServiceUrl { get; init; }

    /// <summary>
    /// Agency inbox email for support submissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("support_email")]
    [Format(FormatKind.Email)]
    public string? SupportEmail { get; init; }

    /// <summary>
    /// From name for branded emails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email_from_name")]
    public string? EmailFromName { get; init; }

    /// <summary>
    /// From email address for branded emails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email_from_address")]
    public string? EmailFromAddress { get; init; }

    /// <summary>
    /// Whether agency staff access Aidelly at a custom domain.
    /// </summary>
    [JsonPropertyName("agency_staff_uses_custom_domain")]
    public required bool AgencyStaffUsesCustomDomain { get; init; }

    /// <summary>
    /// Whether to show OAuth interstitial before redirects.
    /// </summary>
    [JsonPropertyName("show_oauth_interstitial")]
    public required bool ShowOauthInterstitial { get; init; }

    /// <summary>
    /// Hide earnings/monetization from white-label clients.
    /// </summary>
    [JsonPropertyName("hide_earn")]
    public required bool HideEarn { get; init; }

    /// <summary>
    /// Hide rewards and gamification surfaces.
    /// </summary>
    [JsonPropertyName("hide_rewards")]
    public required bool HideRewards { get; init; }

    /// <summary>
    /// Hide feature request UI.
    /// </summary>
    [JsonPropertyName("hide_feature_requests")]
    public required bool HideFeatureRequests { get; init; }

    /// <summary>
    /// Hide tier/plan badges.
    /// </summary>
    [JsonPropertyName("hide_tier_badge")]
    public required bool HideTierBadge { get; init; }

    /// <summary>
    /// Hide leaderboard surfaces.
    /// </summary>
    [JsonPropertyName("hide_leaderboards")]
    public required bool HideLeaderboards { get; init; }

    /// <summary>
    /// Tri-state override for member welcome emails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppress_member_welcome_email")]
    public bool? SuppressMemberWelcomeEmail { get; init; }

    /// <summary>
    /// Watermark image URL for reports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("watermark_url")]
    [Format(FormatKind.Uri)]
    public string? WatermarkUrl { get; init; }

    /// <summary>
    /// Watermark configuration object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("watermark_settings")]
    public IReadOnlyDictionary<string, JsonElement>? WatermarkSettings
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Whether watermark appears on newly generated reports.
    /// </summary>
    [JsonPropertyName("watermark_enabled_by_default")]
    public required bool WatermarkEnabledByDefault { get; init; }

    /// <summary>
    /// Current custom domain status and DNS instructions (read-only).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domain")]
    public WhiteLabelDomainWhiteLabelConfig? Domain { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WhiteLabelConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BrandName.ValueEquals(other.BrandName)
            && PrimaryColor.ValueEquals(other.PrimaryColor)
            && ButtonTextColor.ValueEquals(other.ButtonTextColor)
            && LogoUrl.ValueEquals(other.LogoUrl)
            && DarkLogoUrl.ValueEquals(other.DarkLogoUrl)
            && SidebarLogoMode.ValueEquals(other.SidebarLogoMode)
            && SidebarFullLogoUrl.ValueEquals(other.SidebarFullLogoUrl)
            && SidebarDarkFullLogoUrl.ValueEquals(other.SidebarDarkFullLogoUrl)
            && LogoTextFontUrl.ValueEquals(other.LogoTextFontUrl)
            && LogoTextFontFamily.ValueEquals(other.LogoTextFontFamily)
            && LogoTextFontFormat.ValueEquals(other.LogoTextFontFormat)
            && LogoTextFontStoragePath.ValueEquals(other.LogoTextFontStoragePath)
            && LogoTextFontLicenseAttestedAt.ValueEquals(other.LogoTextFontLicenseAttestedAt)
            && FaviconUrl.ValueEquals(other.FaviconUrl)
            && OgImageUrl.ValueEquals(other.OgImageUrl)
            && SupportUrl.ValueEquals(other.SupportUrl)
            && HelpMenuUrl.ValueEquals(other.HelpMenuUrl)
            && PrivacyPolicyUrl.ValueEquals(other.PrivacyPolicyUrl)
            && TermsOfServiceUrl.ValueEquals(other.TermsOfServiceUrl)
            && SupportEmail.ValueEquals(other.SupportEmail)
            && EmailFromName.ValueEquals(other.EmailFromName)
            && EmailFromAddress.ValueEquals(other.EmailFromAddress)
            && AgencyStaffUsesCustomDomain.ValueEquals(other.AgencyStaffUsesCustomDomain)
            && ShowOauthInterstitial.ValueEquals(other.ShowOauthInterstitial)
            && HideEarn.ValueEquals(other.HideEarn)
            && HideRewards.ValueEquals(other.HideRewards)
            && HideFeatureRequests.ValueEquals(other.HideFeatureRequests)
            && HideTierBadge.ValueEquals(other.HideTierBadge)
            && HideLeaderboards.ValueEquals(other.HideLeaderboards)
            && SuppressMemberWelcomeEmail.ValueEquals(other.SuppressMemberWelcomeEmail)
            && WatermarkUrl.ValueEquals(other.WatermarkUrl)
            && WatermarkSettings.ValueEquals(other.WatermarkSettings)
            && WatermarkEnabledByDefault.ValueEquals(other.WatermarkEnabledByDefault)
            && Domain.ValueEquals(other.Domain)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BrandName);
        hash.AddValue(PrimaryColor);
        hash.AddValue(ButtonTextColor);
        hash.AddValue(LogoUrl);
        hash.AddValue(DarkLogoUrl);
        hash.AddValue(SidebarLogoMode);
        hash.AddValue(SidebarFullLogoUrl);
        hash.AddValue(SidebarDarkFullLogoUrl);
        hash.AddValue(LogoTextFontUrl);
        hash.AddValue(LogoTextFontFamily);
        hash.AddValue(LogoTextFontFormat);
        hash.AddValue(LogoTextFontStoragePath);
        hash.AddValue(LogoTextFontLicenseAttestedAt);
        hash.AddValue(FaviconUrl);
        hash.AddValue(OgImageUrl);
        hash.AddValue(SupportUrl);
        hash.AddValue(HelpMenuUrl);
        hash.AddValue(PrivacyPolicyUrl);
        hash.AddValue(TermsOfServiceUrl);
        hash.AddValue(SupportEmail);
        hash.AddValue(EmailFromName);
        hash.AddValue(EmailFromAddress);
        hash.AddValue(AgencyStaffUsesCustomDomain);
        hash.AddValue(ShowOauthInterstitial);
        hash.AddValue(HideEarn);
        hash.AddValue(HideRewards);
        hash.AddValue(HideFeatureRequests);
        hash.AddValue(HideTierBadge);
        hash.AddValue(HideLeaderboards);
        hash.AddValue(SuppressMemberWelcomeEmail);
        hash.AddValue(WatermarkUrl);
        hash.AddValue(WatermarkSettings);
        hash.AddValue(WatermarkEnabledByDefault);
        hash.AddValue(Domain);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
