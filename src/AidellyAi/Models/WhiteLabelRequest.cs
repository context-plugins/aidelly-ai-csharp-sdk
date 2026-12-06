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

public record WhiteLabelRequest
{
    /// <summary>
    /// Agency brand name shown to white-label clients.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brand_name")]
    [StringLength(80, MinimumLength = 1)]
    public string? BrandName { get; init; }

    /// <summary>
    /// Hex color for primary brand color (e.g.,
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primary_color")]
    [RegularExpression("^#[0-9A-Fa-f]{6}$")]
    public string? PrimaryColor { get; init; }

    /// <summary>
    /// Text/icon color on brand-colored buttons. 'auto' derives from luminance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("button_text_color")]
    public ButtonTextColorWhiteLabelRequest? ButtonTextColor { get; init; }

    /// <summary>
    /// Light-mode square logo URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logo_url")]
    [Format(FormatKind.Uri)]
    public string? LogoUrl { get; init; }

    /// <summary>
    /// Dark-mode square logo URL. Falls back to logo_url if not set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dark_logo_url")]
    [Format(FormatKind.Uri)]
    public string? DarkLogoUrl { get; init; }

    /// <summary>
    /// Sidebar rendering mode — square mark+text or full logo image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sidebar_logo_mode")]
    public SidebarLogoModeWhiteLabelRequest? SidebarLogoMode { get; init; }

    /// <summary>
    /// Light-mode full sidebar logo URL (both mark and text).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sidebar_full_logo_url")]
    [Format(FormatKind.Uri)]
    public string? SidebarFullLogoUrl { get; init; }

    /// <summary>
    /// Dark-mode full sidebar logo URL. Falls back to sidebar_full_logo_url if not set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sidebar_dark_full_logo_url")]
    [Format(FormatKind.Uri)]
    public string? SidebarDarkFullLogoUrl { get; init; }

    /// <summary>
    /// Custom font URL for logo text in mark_text mode (must use https).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logo_text_font_url")]
    [Format(FormatKind.Uri)]
    public string? LogoTextFontUrl { get; init; }

    /// <summary>
    /// Font family name for logo text rendering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logo_text_font_family")]
    [MaxLength(64)]
    public string? LogoTextFontFamily { get; init; }

    /// <summary>
    /// Font file format (woff2, woff, ttf, or otf).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logo_text_font_format")]
    public LogoTextFontFormatWhiteLabelRequest? LogoTextFontFormat { get; init; }

    /// <summary>
    /// Internal storage path for the uploaded font file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logo_text_font_storage_path")]
    [MaxLength(512)]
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
    /// URL to agency support/help page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("support_url")]
    [Format(FormatKind.Uri)]
    public string? SupportUrl { get; init; }

    /// <summary>
    /// URL for in-app help menu links.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("help_menu_url")]
    [Format(FormatKind.Uri)]
    public string? HelpMenuUrl { get; init; }

    /// <summary>
    /// Privacy policy URL for branded emails and legal links.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privacy_policy_url")]
    [Format(FormatKind.Uri)]
    public string? PrivacyPolicyUrl { get; init; }

    /// <summary>
    /// Terms of service URL for branded emails and legal links.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("terms_of_service_url")]
    [Format(FormatKind.Uri)]
    public string? TermsOfServiceUrl { get; init; }

    /// <summary>
    /// Agency inbox email for white-label support submissions.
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
    [MaxLength(80)]
    public string? EmailFromName { get; init; }

    /// <summary>
    /// From email address for branded emails (must use a verified sending domain).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email_from_address")]
    [MaxLength(254)]
    public string? EmailFromAddress { get; init; }

    /// <summary>
    /// Whether agency staff access Aidelly at a custom domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agency_staff_uses_custom_domain")]
    public bool? AgencyStaffUsesCustomDomain { get; init; }

    /// <summary>
    /// Whether to show OAuth interstitial before social platform redirects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("show_oauth_interstitial")]
    public bool? ShowOauthInterstitial { get; init; }

    /// <summary>
    /// Hide earnings/monetization surfaces from white-label clients.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hide_earn")]
    public bool? HideEarn { get; init; }

    /// <summary>
    /// Hide rewards and gamification surfaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hide_rewards")]
    public bool? HideRewards { get; init; }

    /// <summary>
    /// Hide feature request UI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hide_feature_requests")]
    public bool? HideFeatureRequests { get; init; }

    /// <summary>
    /// Hide tier/plan badges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hide_tier_badge")]
    public bool? HideTierBadge { get; init; }

    /// <summary>
    /// Tri-state override for member welcome emails.
    /// null = use plan default, true/false = explicit override.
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
    /// Watermark configuration object (null resets to defaults).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("watermark_settings")]
    public IReadOnlyDictionary<string, JsonElement>? WatermarkSettings
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Whether to include watermark on newly generated reports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("watermark_enabled_by_default")]
    public bool? WatermarkEnabledByDefault { get; init; }

    /// <summary>
    /// Optional saved branding preset snapshot.
    /// Set to null to clear the preset; omit to leave alone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("saved_brand_preset")]
    public IReadOnlyDictionary<string, JsonElement>? SavedBrandPreset
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WhiteLabelRequest? other)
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
            && SuppressMemberWelcomeEmail.ValueEquals(other.SuppressMemberWelcomeEmail)
            && WatermarkUrl.ValueEquals(other.WatermarkUrl)
            && WatermarkSettings.ValueEquals(other.WatermarkSettings)
            && WatermarkEnabledByDefault.ValueEquals(other.WatermarkEnabledByDefault)
            && SavedBrandPreset.ValueEquals(other.SavedBrandPreset)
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
        hash.AddValue(SuppressMemberWelcomeEmail);
        hash.AddValue(WatermarkUrl);
        hash.AddValue(WatermarkSettings);
        hash.AddValue(WatermarkEnabledByDefault);
        hash.AddValue(SavedBrandPreset);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
