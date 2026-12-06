using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record Preview
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourcePost")]
    public IReadOnlyDictionary<string, JsonElement>? SourcePost
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("derivedPosts")]
    public IReadOnlyList<DerivedPost>? DerivedPosts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Preview? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourcePost.ValueEquals(other.SourcePost)
            && DerivedPosts.ValueEquals(other.DerivedPosts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourcePost);
        hash.AddValue(DerivedPosts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
