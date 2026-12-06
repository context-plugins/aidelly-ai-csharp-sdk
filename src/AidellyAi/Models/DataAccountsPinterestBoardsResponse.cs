using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record DataAccountsPinterestBoardsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("boards")]
    public IReadOnlyList<Board>? Boards { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bookmark")]
    public string? Bookmark { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connection_id")]
    public Guid? ConnectionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DataAccountsPinterestBoardsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Boards.ValueEquals(other.Boards)
            && Bookmark.ValueEquals(other.Bookmark)
            && ConnectionId.ValueEquals(other.ConnectionId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Boards);
        hash.AddValue(Bookmark);
        hash.AddValue(ConnectionId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
