using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

/// <summary>
/// DNS records required for domain verification.
/// </summary>
public record DnsInstructions
{
    /// <summary>
    /// DNS provider (e.g., 'vercel').
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("provider")]
    public string? Provider { get; init; }

    /// <summary>
    /// Hostname to configure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostname")]
    public string? Hostname { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("records")]
    public IReadOnlyList<Record>? Records { get; init; }

    /// <summary>
    /// Alternative DNS records if primary fails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fallbackRecords")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? FallbackRecords
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DnsInstructions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Provider.ValueEquals(other.Provider)
            && Hostname.ValueEquals(other.Hostname)
            && Records.ValueEquals(other.Records)
            && FallbackRecords.ValueEquals(other.FallbackRecords)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Provider);
        hash.AddValue(Hostname);
        hash.AddValue(Records);
        hash.AddValue(FallbackRecords);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
