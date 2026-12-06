using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

/// <summary>
/// Auto-posts a comment on the published post. Honored on platforms
/// whose <c>capabilities.firstComment</c> is true (Facebook, Instagram,
/// LinkedIn, YouTube, X, Bluesky, Threads).
/// </summary>
public record FirstComment
{
    /// <summary>
    /// Global comment text. Default for every capable platform.
    /// </summary>
    [JsonPropertyName("text")]
    [StringLength(2200, MinimumLength = 1)]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Per-platform override (<c>{ instagram: "...", facebook: "..." }</c>).
    /// Falls back to <c>text</c> when missing or empty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("overrides")]
    public IReadOnlyDictionary<string, string>? Overrides
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Minutes to wait after the main publish before posting the
    /// comment. Fully honored on scheduled posts (Inngest sleep);
    /// best-effort on immediate publishes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delay_minutes")]
    public DelayMinutes? DelayMinutes { get; init; }

    public virtual bool Equals(FirstComment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Text.ValueEquals(other.Text)
            && Overrides.ValueEquals(other.Overrides)
            && DelayMinutes.ValueEquals(other.DelayMinutes);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Text);
        hash.AddValue(Overrides);
        hash.AddValue(DelayMinutes);

        return hash.ToHashCode();
    }
}
