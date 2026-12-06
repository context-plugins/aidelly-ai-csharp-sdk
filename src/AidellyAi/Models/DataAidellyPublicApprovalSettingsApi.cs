using System.Text.Json.Serialization;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record DataAidellyPublicApprovalSettingsApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requireMemberApproval")]
    public bool? RequireMemberApproval { get; init; }

    /// <summary>
    /// When true, posts created by the workspace owner wait for explicit owner approval.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requireOwnerReview")]
    public bool? RequireOwnerReview { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canEdit")]
    public bool? CanEdit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canEditOwnerReview")]
    public bool? CanEditOwnerReview { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
