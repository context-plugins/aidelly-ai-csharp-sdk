using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record UpdateScheduledPostRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduled_at")]
    public DateTimeOffset? ScheduledAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// Replacement post content. <c>payload.media</c> accepts URL objects, objects with <c>media_id</c>, or bare media-library UUID strings owned by the selected workspace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("payload")]
    public IReadOnlyDictionary<string, JsonElement>? Payload
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recycle")]
    [MaxLength(6)]
    public IReadOnlyList<RecycleEntry>? Recycle { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateScheduledPostRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScheduledAt.ValueEquals(other.ScheduledAt)
            && Timezone.ValueEquals(other.Timezone)
            && Payload.ValueEquals(other.Payload)
            && Recycle.ValueEquals(other.Recycle)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScheduledAt);
        hash.AddValue(Timezone);
        hash.AddValue(Payload);
        hash.AddValue(Recycle);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
