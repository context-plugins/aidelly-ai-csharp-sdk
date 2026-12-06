using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record DataAgencyOverviewResponse
{
    /// <summary>
    /// IANA timezone the day window was computed in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("day_start")]
    public DateTimeOffset? DayStart { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("day_end")]
    public DateTimeOffset? DayEnd { get; init; }

    /// <summary>
    /// Sums across all returned workspaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("totals")]
    public Totals? Totals { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspaces")]
    public IReadOnlyList<WorkspaceData>? Workspaces { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataAgencyOverviewResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Timezone.ValueEquals(other.Timezone)
            && DayStart.ValueEquals(other.DayStart)
            && DayEnd.ValueEquals(other.DayEnd)
            && Totals.ValueEquals(other.Totals)
            && Workspaces.ValueEquals(other.Workspaces)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Timezone);
        hash.AddValue(DayStart);
        hash.AddValue(DayEnd);
        hash.AddValue(Totals);
        hash.AddValue(Workspaces);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
