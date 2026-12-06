using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Core.Validation;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Models;

public record DataAidellyPublicMediaApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("media_id")]
    public Guid? MediaId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bucket")]
    public string? Bucket { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storage_path")]
    public string? StoragePath { get; init; }

    /// <summary>
    /// Stable readable URL to use in <c>content.media[].url</c> when creating posts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("read_url")]
    [Format(FormatKind.Uri)]
    public string? ReadUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content_type")]
    public string? ContentType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("file_size")]
    [Minimum(1)]
    public int? FileSize { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
