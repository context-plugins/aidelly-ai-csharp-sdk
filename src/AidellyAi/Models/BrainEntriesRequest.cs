using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record BrainEntriesRequest
{
    [JsonPropertyName("type")]
    public required TypeEnum Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("title")]
    [StringLength(200, MinimumLength = 1)]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("content")]
    [StringLength(5000, MinimumLength = 1)]
    public required string Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    [MaxLength(20)]
    public IReadOnlyList<string>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platforms")]
    [MaxLength(20)]
    public IReadOnlyList<string>? Platforms { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("importance")]
    [Minimum(1)]
    [Maximum(10)]
    public int? Importance { get; init; }

    /// <summary>
    /// Pin the entry. Not supported for scope=agency (400 BRAIN_AGENCY_PIN_UNSUPPORTED); pin agency entries in the Brain page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pinned")]
    public bool? Pinned { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("valid_until")]
    public DateTimeOffset? ValidUntil { get; init; }

    /// <summary>
    /// Target Brain. workspace (default) saves memory-backed knowledge to the selected workspace. agency saves to the agency Brain shared with the agency's client workspaces; it needs the agency owner, or Agency Team staff with manage_agency_brain, on the Agency plan. Agency entries have no memory_id; use entry.id.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scope")]
    public ScopeBrainEntriesRequest? Scope { get; init; } = ScopeBrainEntriesRequest.Workspace;

    public virtual bool Equals(BrainEntriesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Title.ValueEquals(other.Title)
            && Content.ValueEquals(other.Content)
            && Tags.ValueEquals(other.Tags)
            && Platforms.ValueEquals(other.Platforms)
            && Importance.ValueEquals(other.Importance)
            && Pinned.ValueEquals(other.Pinned)
            && ValidUntil.ValueEquals(other.ValidUntil)
            && Scope.ValueEquals(other.Scope);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Title);
        hash.AddValue(Content);
        hash.AddValue(Tags);
        hash.AddValue(Platforms);
        hash.AddValue(Importance);
        hash.AddValue(Pinned);
        hash.AddValue(ValidUntil);
        hash.AddValue(Scope);

        return hash.ToHashCode();
    }
}
