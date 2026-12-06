using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record EnvelopeBase
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    [JsonPropertyName("request_id")]
    public required Guid RequestId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
