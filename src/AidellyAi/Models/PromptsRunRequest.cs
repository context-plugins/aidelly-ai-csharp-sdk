using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Models.AnyOf;

namespace AidellyAi.Models;

public record PromptsRunRequest
{
    /// <summary>
    /// Key-value pairs for prompt template variables
    /// </summary>
    [JsonPropertyName("input_values")]
    public required IReadOnlyDictionary<string, InputValues> InputValues
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PromptsRunRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InputValues.ValueEquals(other.InputValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InputValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
