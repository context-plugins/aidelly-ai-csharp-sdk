using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record Report
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// Report name
    /// </summary>
    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Start date for analytics (ISO 8601)
    /// </summary>
    [JsonPropertyName("date_range_start")]
    public required DateTimeOffset DateRangeStart { get; init; }

    /// <summary>
    /// End date for analytics (ISO 8601)
    /// </summary>
    [JsonPropertyName("date_range_end")]
    public required DateTimeOffset DateRangeEnd { get; init; }

    /// <summary>
    /// Generated report snapshot with metrics and visualizations
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshot")]
    public IReadOnlyDictionary<string, JsonElement>? Snapshot
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Report section identifiers included in the snapshot
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sections")]
    public IReadOnlyList<string>? Sections { get; init; }

    /// <summary>
    /// Free-form commentary attached to the report
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commentary")]
    public string? Commentary { get; init; }

    /// <summary>
    /// Generation status (API-created reports are ready)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAidellyPublicReportsApi? Status { get; init; }

    /// <summary>
    /// When the snapshot was generated
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("generated_at")]
    public DateTimeOffset? GeneratedAt { get; init; }

    /// <summary>
    /// Template the report was created from, if any
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("template_id")]
    public Guid? TemplateId { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Report? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Title.ValueEquals(other.Title)
            && DateRangeStart.ValueEquals(other.DateRangeStart)
            && DateRangeEnd.ValueEquals(other.DateRangeEnd)
            && Snapshot.ValueEquals(other.Snapshot)
            && Sections.ValueEquals(other.Sections)
            && Commentary.ValueEquals(other.Commentary)
            && Status.ValueEquals(other.Status)
            && GeneratedAt.ValueEquals(other.GeneratedAt)
            && TemplateId.ValueEquals(other.TemplateId)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Title);
        hash.AddValue(DateRangeStart);
        hash.AddValue(DateRangeEnd);
        hash.AddValue(Snapshot);
        hash.AddValue(Sections);
        hash.AddValue(Commentary);
        hash.AddValue(Status);
        hash.AddValue(GeneratedAt);
        hash.AddValue(TemplateId);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
