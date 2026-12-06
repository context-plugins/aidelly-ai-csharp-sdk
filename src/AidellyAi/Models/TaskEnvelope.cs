using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record TaskEnvelope
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    [JsonPropertyName("request_id")]
    public required Guid RequestId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public DataAidellyPublicTasksApi? Data { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
