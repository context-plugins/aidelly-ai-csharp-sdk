using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Models;

public record Guardrails
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxRepliesPerConversationPerDay")]
    [Minimum(1)]
    [Maximum(10)]
    public int? MaxRepliesPerConversationPerDay { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("handoffKeywords")]
    [MaxLength(10)]
    public IReadOnlyList<string>? HandoffKeywords { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quietHours")]
    public QuietHours? QuietHours { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Guardrails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MaxRepliesPerConversationPerDay.ValueEquals(other.MaxRepliesPerConversationPerDay)
            && HandoffKeywords.ValueEquals(other.HandoffKeywords)
            && QuietHours.ValueEquals(other.QuietHours)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MaxRepliesPerConversationPerDay);
        hash.AddValue(HandoffKeywords);
        hash.AddValue(QuietHours);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
