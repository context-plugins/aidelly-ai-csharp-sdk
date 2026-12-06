using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Models;

public record MediaUploadUrlRequest
{
    [JsonPropertyName("file_name")]
    [MinLength(1)]
    public required string FileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("content_type")]
    [MinLength(3)]
    public required string ContentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Maximum 2 GB.
    /// </summary>
    [JsonPropertyName("file_size")]
    [Minimum(1)]
    [Maximum(2147483647)]
    public required int FileSize { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("folder")]
    [StringLength(100, MinimumLength = 1)]
    public string? Folder { get; init; }
}
