using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;

namespace AidellyAi.Models;

/// <summary>
/// Native thread composition. Honored on platforms whose
/// <c>capabilities.thread</c> is true (X, Bluesky, Threads). Each part
/// publishes as a reply chained off the previous one. <c>parts[0]</c>
/// is the root post and shares text with <c>content.text</c>.
/// </summary>
public record ThreadModel
{
    [JsonPropertyName("parts")]
    [MinLength(2)]
    [MaxLength(25)]
    public required IReadOnlyList<Part> Parts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Per-platform override (<c>{ twitter: [...], bluesky: [...] }</c>).
    /// Falls back to <c>parts</c> when missing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overrides")]
    public IReadOnlyDictionary<string, JsonElement>? Overrides
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    public virtual bool Equals(ThreadModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Parts.ValueEquals(other.Parts)
            && Overrides.ValueEquals(other.Overrides);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Parts);
        hash.AddValue(Overrides);

        return hash.ToHashCode();
    }
}
