using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Models.AnyOf;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record ConnectEcommerceStoreRequest
{
    [JsonPropertyName("provider")]
    public required EcommerceProvider Provider
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("shopDomain")]
    public required string ShopDomain
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("credentials")]
    public required CredentialsConnectEcommerceStoreRequestOneOf Credentials
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
