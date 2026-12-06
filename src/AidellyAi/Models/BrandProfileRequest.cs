using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Core.Validation;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record BrandProfileRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("business_name")]
    [MaxLength(200)]
    public string? BusinessName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("website")]
    [MaxLength(500)]
    [Format(FormatKind.Uri)]
    public string? Website { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("industry")]
    [MaxLength(100)]
    public string? Industry { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("position")]
    [MaxLength(200)]
    public string? Position { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("contact_email")]
    [MaxLength(320)]
    [Format(FormatKind.Email)]
    public string? ContactEmail { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("primary_color")]
    [RegularExpression("^#[0-9A-Fa-f]{6}$")]
    public string? PrimaryColor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secondary_color")]
    [RegularExpression("^#[0-9A-Fa-f]{6}$")]
    public string? SecondaryColor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brand_voice")]
    public BrandVoice? BrandVoice { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("goals")]
    [MaxLength(20)]
    public IReadOnlyList<string>? Goals { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("writing_style")]
    [MaxLength(1000)]
    public string? WritingStyle { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("target_audience")]
    [MaxLength(2000)]
    public string? TargetAudience { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BrandProfileRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BusinessName.ValueEquals(other.BusinessName)
            && Website.ValueEquals(other.Website)
            && Industry.ValueEquals(other.Industry)
            && Position.ValueEquals(other.Position)
            && ContactEmail.ValueEquals(other.ContactEmail)
            && PrimaryColor.ValueEquals(other.PrimaryColor)
            && SecondaryColor.ValueEquals(other.SecondaryColor)
            && BrandVoice.ValueEquals(other.BrandVoice)
            && Goals.ValueEquals(other.Goals)
            && WritingStyle.ValueEquals(other.WritingStyle)
            && TargetAudience.ValueEquals(other.TargetAudience)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BusinessName);
        hash.AddValue(Website);
        hash.AddValue(Industry);
        hash.AddValue(Position);
        hash.AddValue(ContactEmail);
        hash.AddValue(PrimaryColor);
        hash.AddValue(SecondaryColor);
        hash.AddValue(BrandVoice);
        hash.AddValue(Goals);
        hash.AddValue(WritingStyle);
        hash.AddValue(TargetAudience);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
