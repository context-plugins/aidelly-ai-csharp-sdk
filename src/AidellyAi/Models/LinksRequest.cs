using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Core.Validation;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Models;

public record LinksRequest
{
    [JsonPropertyName("target_url")]
    [MaxLength(2048)]
    [Format(FormatKind.Uri)]
    public required string TargetUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional originating platform identifier (e.g. <c>instagram</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_platform")]
    public string? SourcePlatform { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
