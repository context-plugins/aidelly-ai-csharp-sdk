using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record BrainDocumentsUploadUrlRequest
{
    [JsonPropertyName("file_name")]
    [StringLength(200, MinimumLength = 1)]
    public required string FileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("content_type")]
    public required ContentType ContentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// File size in bytes (10 MB max).
    /// </summary>
    [JsonPropertyName("file_size")]
    [Minimum(1)]
    [Maximum(10485760)]
    public required int FileSize { get; init; }
}
