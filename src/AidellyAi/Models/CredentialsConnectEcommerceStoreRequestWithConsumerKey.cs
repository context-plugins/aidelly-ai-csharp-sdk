using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

/// <summary>
/// WooCommerce REST API credentials.
/// </summary>
public record CredentialsConnectEcommerceStoreRequestWithConsumerKey
{
    [JsonPropertyName("consumerKey")]
    public required string ConsumerKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("consumerSecret")]
    public required string ConsumerSecret
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
