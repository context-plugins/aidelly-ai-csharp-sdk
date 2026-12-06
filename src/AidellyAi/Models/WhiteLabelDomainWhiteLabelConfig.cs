using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

/// <summary>
/// Current custom domain status and DNS instructions (read-only).
/// </summary>
public record WhiteLabelDomainWhiteLabelConfig
{
    /// <summary>
    /// Custom domain hostname.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostname")]
    public string? Hostname { get; init; }

    /// <summary>
    /// Domain verification status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAidellyPublicWhiteLabelApi? Status { get; init; }

    /// <summary>
    /// ISO timestamp when domain was verified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verified_at")]
    public DateTimeOffset? VerifiedAt { get; init; }

    /// <summary>
    /// DNS records required for domain verification.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dns_instructions")]
    public DnsInstructions? DnsInstructions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
