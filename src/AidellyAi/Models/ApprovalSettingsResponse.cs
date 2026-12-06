using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record ApprovalSettingsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requireMemberApproval")]
    public bool? RequireMemberApproval { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requireOwnerReview")]
    public bool? RequireOwnerReview { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requiredApproverIds")]
    public IReadOnlyList<Guid>? RequiredApproverIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approvalsDefaultTab")]
    public string? ApprovalsDefaultTab { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canEdit")]
    public bool? CanEdit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canEditOwnerReview")]
    public bool? CanEditOwnerReview { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApprovalSettingsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RequireMemberApproval.ValueEquals(other.RequireMemberApproval)
            && RequireOwnerReview.ValueEquals(other.RequireOwnerReview)
            && RequiredApproverIds.ValueEquals(other.RequiredApproverIds)
            && ApprovalsDefaultTab.ValueEquals(other.ApprovalsDefaultTab)
            && CanEdit.ValueEquals(other.CanEdit)
            && CanEditOwnerReview.ValueEquals(other.CanEditOwnerReview)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RequireMemberApproval);
        hash.AddValue(RequireOwnerReview);
        hash.AddValue(RequiredApproverIds);
        hash.AddValue(ApprovalsDefaultTab);
        hash.AddValue(CanEdit);
        hash.AddValue(CanEditOwnerReview);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
