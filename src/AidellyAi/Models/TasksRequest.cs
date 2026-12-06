using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record TasksRequest
{
    /// <summary>
    /// Task title.
    /// </summary>
    [JsonPropertyName("title")]
    [StringLength(500, MinimumLength = 1)]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Task description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(20000)]
    public string? Description { get; init; }

    /// <summary>
    /// Task status (default "todo").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusTasksRequest? Status { get; init; }

    /// <summary>
    /// Task priority (default "normal").
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public PriorityTasksRequest? Priority { get; init; }

    /// <summary>
    /// UUID of assignee (must be an active workspace member).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assignee_user_id")]
    public Guid? AssigneeUserId { get; init; }

    /// <summary>
    /// ISO 8601 due date/time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("due_at")]
    public DateTimeOffset? DueAt { get; init; }

    /// <summary>
    /// UUID of linked post (mutually exclusive with linked_idea_id).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linked_post_id")]
    public Guid? LinkedPostId { get; init; }

    /// <summary>
    /// UUID of linked idea (mutually exclusive with linked_post_id).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linked_idea_id")]
    public Guid? LinkedIdeaId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
