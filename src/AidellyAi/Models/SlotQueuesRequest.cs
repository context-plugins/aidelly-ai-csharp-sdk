using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Models;

public record SlotQueuesRequest
{
    /// <summary>
    /// 0=Sunday through 6=Saturday
    /// </summary>
    [JsonPropertyName("weekday")]
    [Minimum(0)]
    [Maximum(6)]
    public required int Weekday { get; init; }

    [JsonPropertyName("hour")]
    [Minimum(0)]
    [Maximum(23)]
    public required int Hour { get; init; }

    [JsonPropertyName("minute")]
    [Minimum(0)]
    [Maximum(59)]
    public required int Minute { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
