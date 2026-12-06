using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record InboxAutomationsRequest
{
    /// <summary>
    /// Instagram account id or Facebook Page id from the workspace's connected accounts.
    /// </summary>
    [JsonPropertyName("platformAccountId")]
    [StringLength(255, MinimumLength = 1)]
    public required string PlatformAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("message")]
    [StringLength(5000, MinimumLength = 1)]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Required when triggerEvent is <c>comment</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("keyword")]
    [StringLength(100, MinimumLength = 1)]
    public string? Keyword { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchType")]
    public MatchType? MatchType { get; init; } = MatchType.Contains;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("campaignDurationDays")]
    public CampaignDurationDays? CampaignDurationDays { get; init; } = CampaignDurationDays.Value30;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerEvent")]
    public TriggerEvent? TriggerEvent { get; init; } = TriggerEvent.Comment;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("responseMode")]
    public ResponseMode? ResponseMode { get; init; } = ResponseMode.Template;

    /// <summary>
    /// Optional. Derived from the selected account when omitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public PlatformAidellyPublicInboxApi? Platform { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("guardrails")]
    public Guardrails? Guardrails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
