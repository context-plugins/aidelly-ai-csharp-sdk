using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record IdeaCard
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("workspace_id")]
    public required Guid WorkspaceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_by_user_id")]
    public Guid? CreatedByUserId { get; init; }

    [JsonPropertyName("title")]
    [MaxLength(200)]
    public required string? Title { get; init; }

    [JsonPropertyName("tags")]
    public required IReadOnlyList<string> Tags
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("pinned")]
    public required bool Pinned { get; init; }

    [JsonPropertyName("status")]
    public required IdeaStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How the idea was started.
    /// </summary>
    [JsonPropertyName("origin")]
    public required IdeaOrigin Origin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seed_topic")]
    public string? SeedTopic { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("updated_at")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonPropertyName("last_activity_at")]
    public required DateTimeOffset LastActivityAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("archived_at")]
    public DateTimeOffset? ArchivedAt { get; init; }

    /// <summary>
    /// Total entries (text + audio) on this idea.
    /// </summary>
    [JsonPropertyName("entry_count")]
    [Minimum(0)]
    public required int EntryCount { get; init; }

    /// <summary>
    /// First ~280 chars of the most recent entry, for the card body.
    /// </summary>
    [JsonPropertyName("preview")]
    public required string Preview
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// True when at least one entry is an audio note.
    /// </summary>
    [JsonPropertyName("has_audio")]
    public required bool HasAudio { get; init; }

    /// <summary>
    /// Number of polished outputs the idea has produced.
    /// </summary>
    [JsonPropertyName("polish_count")]
    [Minimum(0)]
    public required int PolishCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdeaCard? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && WorkspaceId.ValueEquals(other.WorkspaceId)
            && CreatedByUserId.ValueEquals(other.CreatedByUserId)
            && Title.ValueEquals(other.Title)
            && Tags.ValueEquals(other.Tags)
            && Pinned.ValueEquals(other.Pinned)
            && Status.ValueEquals(other.Status)
            && Origin.ValueEquals(other.Origin)
            && SeedTopic.ValueEquals(other.SeedTopic)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && LastActivityAt.ValueEquals(other.LastActivityAt)
            && ArchivedAt.ValueEquals(other.ArchivedAt)
            && EntryCount.ValueEquals(other.EntryCount)
            && Preview.ValueEquals(other.Preview)
            && HasAudio.ValueEquals(other.HasAudio)
            && PolishCount.ValueEquals(other.PolishCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(WorkspaceId);
        hash.AddValue(CreatedByUserId);
        hash.AddValue(Title);
        hash.AddValue(Tags);
        hash.AddValue(Pinned);
        hash.AddValue(Status);
        hash.AddValue(Origin);
        hash.AddValue(SeedTopic);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(LastActivityAt);
        hash.AddValue(ArchivedAt);
        hash.AddValue(EntryCount);
        hash.AddValue(Preview);
        hash.AddValue(HasAudio);
        hash.AddValue(PolishCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
