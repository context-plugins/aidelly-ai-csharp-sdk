using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record DataAidellyPublicPostApprovalsApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("posts")]
    public IReadOnlyList<PendingApprovalPost>? Posts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canReview")]
    public bool? CanReview { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("viewerRole")]
    public ViewerRole? ViewerRole { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataAidellyPublicPostApprovalsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Posts.ValueEquals(other.Posts)
            && CanReview.ValueEquals(other.CanReview)
            && ViewerRole.ValueEquals(other.ViewerRole)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Posts);
        hash.AddValue(CanReview);
        hash.AddValue(ViewerRole);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
