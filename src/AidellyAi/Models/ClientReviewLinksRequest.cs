using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Core.Validation;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Models;

public record ClientReviewLinksRequest
{
    /// <summary>
    /// Human-readable name for the link
    /// </summary>
    [JsonPropertyName("label")]
    [StringLength(200, MinimumLength = 1)]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional client email for notifications
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("client_email")]
    [MaxLength(320)]
    [Format(FormatKind.Email)]
    public string? ClientEmail { get; init; }

    /// <summary>
    /// Optional expiration timestamp in ISO 8601 format
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
