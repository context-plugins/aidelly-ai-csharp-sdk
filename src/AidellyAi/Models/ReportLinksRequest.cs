using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record ReportLinksRequest
{
    /// <summary>
    /// UUID of the report to share
    /// </summary>
    [JsonPropertyName("report_id")]
    public required Guid ReportId { get; init; }

    /// <summary>
    /// snapshot for static link, live for auto-updating
    /// </summary>
    [JsonPropertyName("mode")]
    public ModeReportLinksRequest Mode { get; init; } = ModeReportLinksRequest.Snapshot;

    /// <summary>
    /// Required for live mode; update frequency
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cadence")]
    public CadenceReportLinksRequest? Cadence { get; init; }

    /// <summary>
    /// Optional expiration timestamp in ISO 8601 format
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expires_at")]
    public DateTimeOffset? ExpiresAt { get; init; }

    /// <summary>
    /// Optional password to protect the share link
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("password")]
    [MinLength(1)]
    public string? Password { get; init; }

    /// <summary>
    /// Optional report template to use for rendering
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("template_id")]
    public Guid? TemplateId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
