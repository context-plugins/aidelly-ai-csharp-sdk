using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Validation;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Models;

public record MediaDirectUploadRequest
{
    [JsonPropertyName("file_name")]
    [MinLength(1)]
    public required string FileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Required when using file_base64 or data_url.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content_type")]
    [MinLength(3)]
    public string? ContentType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("folder")]
    [StringLength(100, MinimumLength = 1)]
    public string? Folder { get; init; }

    /// <summary>
    /// Base64-encoded file bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("file_base64")]
    public string? FileBase64 { get; init; }

    /// <summary>
    /// Data URL such as data:image/png;base64,...
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data_url")]
    public string? DataUrl { get; init; }

    /// <summary>
    /// Public HTTPS URL to fetch server-side.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_url")]
    [Format(FormatKind.Uri)]
    public string? SourceUrl { get; init; }
}
