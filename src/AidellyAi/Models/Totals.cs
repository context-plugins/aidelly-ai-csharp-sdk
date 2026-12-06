using System.Text.Json.Serialization;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

/// <summary>
/// Sums across all returned workspaces.
/// </summary>
public record Totals
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("todaysQueueCount")]
    public int? TodaysQueueCount { get; init; }

    /// <summary>
    /// Failed posts in the last 24 hours.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedRecentCount")]
    public int? FailedRecentCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalsContentPending")]
    public int? ApprovalsContentPending { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalsTeamPending")]
    public int? ApprovalsTeamPending { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inboxPendingCount")]
    public int? InboxPendingCount { get; init; }

    /// <summary>
    /// Credits burned in the current UTC calendar month.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creditsUsedMtd")]
    public int? CreditsUsedMtd { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
