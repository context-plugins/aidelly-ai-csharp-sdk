using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Models;

public record IdeasInterviewQuestionsRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    [Minimum(4)]
    [Maximum(20)]
    public int? Count { get; init; } = 8;

    /// <summary>
    /// Optional steering hint to bias the question set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("steer")]
    public string? Steer { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
