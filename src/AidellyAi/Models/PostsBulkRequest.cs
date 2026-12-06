using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;

namespace AidellyAi.Models;

public record PostsBulkRequest
{
    /// <summary>
    /// Posts to create. Max 50 per request.
    /// </summary>
    [JsonPropertyName("posts")]
    [MinLength(1)]
    [MaxLength(50)]
    public required IReadOnlyList<CreatePostRequest> Posts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    public virtual bool Equals(PostsBulkRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Posts.ValueEquals(other.Posts);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Posts);

        return hash.ToHashCode();
    }
}
