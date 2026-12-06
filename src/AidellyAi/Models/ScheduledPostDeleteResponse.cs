using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record ScheduledPostDeleteResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public Guid? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAidellyPublicScheduledPostsApi? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
