using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record PostsCommentsRequest
{
    /// <summary>
    /// Comment body text (@mentions are parsed automatically)
    /// </summary>
    [JsonPropertyName("text")]
    [StringLength(10000, MinimumLength = 1)]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// ID of parent comment for threaded replies
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parent_comment_id")]
    public Guid? ParentCommentId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
