using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record EcommerceStoresResponseDisconnectEcommerceStore
{
    [JsonPropertyName("success")]
    public bool Success { get; } = true;

    [JsonPropertyName("request_id")]
    public required Guid RequestId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public EcommerceStoreDeleteResponse? Data { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
