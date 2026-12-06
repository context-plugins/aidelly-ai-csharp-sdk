using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record ActivityEvent
{
    /// <summary>
    /// Event ID.
    /// </summary>
    [JsonPropertyName("id")]
    public required int Id { get; init; }

    /// <summary>
    /// Action that occurred (e.g., "post_created", "member_added").
    /// </summary>
    [JsonPropertyName("action")]
    public required string Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of actor that performed the action.
    /// </summary>
    [JsonPropertyName("actor_type")]
    public required ActorType ActorType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of the actor (user UUID if actor_type is "user", null otherwise).
    /// </summary>
    [JsonPropertyName("actor_id")]
    public required Guid? ActorId { get; init; }

    /// <summary>
    /// Type of entity targeted by the action (e.g., "post", "member").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("target_type")]
    public string? TargetType { get; init; }

    /// <summary>
    /// ID of the entity targeted by the action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("target_id")]
    public string? TargetId { get; init; }

    /// <summary>
    /// ISO 8601 timestamp when the action occurred.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
