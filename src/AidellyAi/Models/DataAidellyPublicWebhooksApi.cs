using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record DataAidellyPublicWebhooksApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webhook")]
    public IReadOnlyDictionary<string, JsonElement>? Webhook
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataAidellyPublicWebhooksApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Webhook.ValueEquals(other.Webhook)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Webhook);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
