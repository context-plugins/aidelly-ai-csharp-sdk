using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record ReportSchedule
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// Schedule name, unique per workspace (seeded from the source report's title unless overridden at creation)
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Report template the schedule renders with, if any
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("template_id")]
    public Guid? TemplateId { get; init; }

    /// <summary>
    /// Report section identifiers (copied from the seed report)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sections")]
    public IReadOnlyList<string>? Sections { get; init; }

    /// <summary>
    /// Commentary copied from the seed report
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commentary")]
    public string? Commentary { get; init; }

    /// <summary>
    /// ISO 8601 datetime of the last completed send
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_run_at")]
    public DateTimeOffset? LastRunAt { get; init; }

    /// <summary>
    /// Schedule frequency
    /// </summary>
    [JsonPropertyName("cadence")]
    public required CadenceAidellyPublicReportsApi Cadence
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of email addresses to send reports to
    /// </summary>
    [JsonPropertyName("recipient_emails")]
    public required IReadOnlyList<string> RecipientEmails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ISO 8601 datetime of next scheduled send
    /// </summary>
    [JsonPropertyName("next_run_at")]
    public required DateTimeOffset NextRunAt { get; init; }

    /// <summary>
    /// Whether this schedule is active (false means soft-deleted)
    /// </summary>
    [JsonPropertyName("active")]
    public required bool Active { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReportSchedule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && TemplateId.ValueEquals(other.TemplateId)
            && Sections.ValueEquals(other.Sections)
            && Commentary.ValueEquals(other.Commentary)
            && LastRunAt.ValueEquals(other.LastRunAt)
            && Cadence.ValueEquals(other.Cadence)
            && RecipientEmails.ValueEquals(other.RecipientEmails)
            && NextRunAt.ValueEquals(other.NextRunAt)
            && Active.ValueEquals(other.Active)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(TemplateId);
        hash.AddValue(Sections);
        hash.AddValue(Commentary);
        hash.AddValue(LastRunAt);
        hash.AddValue(Cadence);
        hash.AddValue(RecipientEmails);
        hash.AddValue(NextRunAt);
        hash.AddValue(Active);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
