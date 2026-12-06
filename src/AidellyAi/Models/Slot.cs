using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Models;

public record Slot
{
    /// <summary>
    /// 0=Sunday through 6=Saturday
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("weekday")]
    [Minimum(0)]
    [Maximum(6)]
    public int? Weekday { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hour")]
    [Minimum(0)]
    [Maximum(23)]
    public int? Hour { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minute")]
    [Minimum(0)]
    [Maximum(59)]
    public int? Minute { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
