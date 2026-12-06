using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record CreateIdeaRequest
{
    /// <summary>
    /// Optional human title for the idea card.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    [MaxLength(200)]
    public string? Title { get; init; }

    /// <summary>
    /// How the idea was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("origin")]
    public IdeaOrigin? Origin { get; init; }

    /// <summary>
    /// Originating prompt or trending-topic seed text. When supplied without
    /// an <c>initial_body</c>, this text seeds the idea's first entry.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seed_topic")]
    [MaxLength(500)]
    public string? SeedTopic { get; init; }

    /// <summary>
    /// Optional starter text. Stored as the idea's first timeline entry so
    /// the editor opens with something to build on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initial_body")]
    [MaxLength(20000)]
    public string? InitialBody { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    [MaxLength(12)]
    public IReadOnlyList<string>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateIdeaRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Origin.ValueEquals(other.Origin)
            && SeedTopic.ValueEquals(other.SeedTopic)
            && InitialBody.ValueEquals(other.InitialBody)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Origin);
        hash.AddValue(SeedTopic);
        hash.AddValue(InitialBody);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
