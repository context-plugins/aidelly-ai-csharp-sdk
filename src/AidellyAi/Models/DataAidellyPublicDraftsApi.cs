using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record DataAidellyPublicDraftsApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("drafts")]
    public IReadOnlyList<Draft>? Drafts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pagination")]
    public PaginationAidellyPublicDraftsApi? Pagination { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataAidellyPublicDraftsApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Drafts.ValueEquals(other.Drafts)
            && Pagination.ValueEquals(other.Pagination)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Drafts);
        hash.AddValue(Pagination);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
