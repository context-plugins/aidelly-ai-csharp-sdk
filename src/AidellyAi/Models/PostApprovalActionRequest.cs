using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record PostApprovalActionRequest
{
    [JsonPropertyName("action")]
    public required ActionAidellyPublicPostApprovalsApi Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Required when actioning a single post.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("post_id")]
    public Guid? PostId { get; init; }

    /// <summary>
    /// Required when bulk-actioning multiple posts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("post_ids")]
    public IReadOnlyList<Guid>? PostIds { get; init; }

    /// <summary>
    /// Optional. Stored as the rejection reason on <c>reject</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PostApprovalActionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && PostId.ValueEquals(other.PostId)
            && PostIds.ValueEquals(other.PostIds)
            && Comment.ValueEquals(other.Comment)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(PostId);
        hash.AddValue(PostIds);
        hash.AddValue(Comment);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
