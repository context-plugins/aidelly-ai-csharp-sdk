using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record ReportsRequest
{
    [JsonPropertyName("title")]
    [StringLength(120, MinimumLength = 1)]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("dateRangeStart")]
    public required DateTimeOffset DateRangeStart { get; init; }

    [JsonPropertyName("dateRangeEnd")]
    public required DateTimeOffset DateRangeEnd { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sections")]
    public IReadOnlyList<Section>? Sections { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commentary")]
    [MaxLength(4000)]
    public string? Commentary { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("templateId")]
    public Guid? TemplateId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeComparison")]
    public bool? IncludeComparison { get; init; } = false;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReportsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && DateRangeStart.ValueEquals(other.DateRangeStart)
            && DateRangeEnd.ValueEquals(other.DateRangeEnd)
            && Sections.ValueEquals(other.Sections)
            && Commentary.ValueEquals(other.Commentary)
            && TemplateId.ValueEquals(other.TemplateId)
            && IncludeComparison.ValueEquals(other.IncludeComparison)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(DateRangeStart);
        hash.AddValue(DateRangeEnd);
        hash.AddValue(Sections);
        hash.AddValue(Commentary);
        hash.AddValue(TemplateId);
        hash.AddValue(IncludeComparison);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
