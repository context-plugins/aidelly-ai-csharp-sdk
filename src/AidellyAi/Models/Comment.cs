using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record Comment
{
    /// <summary>
    /// Comment ID
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// ID of the post this comment is on
    /// </summary>
    [JsonPropertyName("post_id")]
    public required Guid PostId { get; init; }

    /// <summary>
    /// ID of parent comment (for threaded replies)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parent_comment_id")]
    public Guid? ParentCommentId { get; init; }

    /// <summary>
    /// Comment text content
    /// </summary>
    [JsonPropertyName("body")]
    public required string Body
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("author")]
    public required Author Author
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// List of @mentioned users (parsed from body)
    /// </summary>
    [JsonPropertyName("mentions")]
    public required IReadOnlyList<Mention> Mentions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Comment creation timestamp
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// Comment last update timestamp
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>
    /// When comment text was last edited (null if never edited)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("edited_at")]
    public DateTimeOffset? EditedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Comment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && PostId.ValueEquals(other.PostId)
            && ParentCommentId.ValueEquals(other.ParentCommentId)
            && Body.ValueEquals(other.Body)
            && Author.ValueEquals(other.Author)
            && Mentions.ValueEquals(other.Mentions)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && EditedAt.ValueEquals(other.EditedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(PostId);
        hash.AddValue(ParentCommentId);
        hash.AddValue(Body);
        hash.AddValue(Author);
        hash.AddValue(Mentions);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(EditedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
