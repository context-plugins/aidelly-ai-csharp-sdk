using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Core.Validation;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record MediumContentWithOptionalReadUrl
{
    /// <summary>
    /// Publishable media URL. Use <c>read_url</c> returned by <c>POST /media/upload-url</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public string? Url { get; init; }

    /// <summary>
    /// MCP-friendly alias for <c>url</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("read_url")]
    [Format(FormatKind.Uri)]
    public string? ReadUrl { get; init; }

    /// <summary>
    /// Media id returned by <c>POST /media/upload-url</c>. Accepted when <c>url</c>/<c>read_url</c> is not available.
    /// </summary>
    [JsonPropertyName("media_id")]
    public required string MediaId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Attachment kind. Optional — resolved from the media-library row when omitted. <c>document</c> is LinkedIn-only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeAidellyPublicPostsApi? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
