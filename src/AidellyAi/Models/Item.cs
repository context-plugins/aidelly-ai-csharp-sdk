using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record Item
{
    /// <summary>
    /// Type of content being queued
    /// </summary>
    [JsonPropertyName("contentType")]
    public required ContentTypeAidellyPublicQueuesApi ContentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of the content item
    /// </summary>
    [JsonPropertyName("contentId")]
    [MinLength(1)]
    public required string ContentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional custom caption to override content default
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("captionOverride")]
    public string? CaptionOverride { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
