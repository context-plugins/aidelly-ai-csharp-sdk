using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record WhiteLabelConfigEnvelope
{
    [JsonInclude]
    [JsonPropertyName("success")]
    public bool Success { get; private init; } = true;

    [JsonPropertyName("data")]
    public required WhiteLabelConfig Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("request_id")]
    public required Guid RequestId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
