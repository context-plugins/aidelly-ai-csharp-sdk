using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record ErrorEnvelopeErrorAidellyPublicPostsApi
{
    [JsonInclude]
    [JsonPropertyName("success")]
    public bool Success { get; private init; } = false;

    [JsonPropertyName("request_id")]
    public required Guid RequestId { get; init; }

    [JsonPropertyName("error")]
    public required ErrorWithDetails Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
