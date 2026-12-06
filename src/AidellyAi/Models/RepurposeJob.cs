using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record RepurposeJob
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("source_type")]
    public required RepurposeSourceType SourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_ref")]
    public string? SourceRef { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_title")]
    public string? SourceTitle { get; init; }

    /// <summary>
    /// Only present on single-job GET responses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_text")]
    public string? SourceText { get; init; }

    /// <summary>
    /// Only present on single-job GET responses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_brief")]
    public string? SourceBrief { get; init; }

    [JsonPropertyName("medium")]
    public required RepurposeMedium Medium
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("shape")]
    public required string Shape
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Generated output payload (shape depends on medium/shape rule).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("output")]
    public JsonElement? Output { get; init; }

    [JsonPropertyName("status")]
    public required RepurposeJobStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimated_credits")]
    public int? EstimatedCredits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("charged_credits")]
    public int? ChargedCredits { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updated_at")]
    public DateTimeOffset? UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RepurposeJob? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && SourceType.ValueEquals(other.SourceType)
            && SourceRef.ValueEquals(other.SourceRef)
            && SourceTitle.ValueEquals(other.SourceTitle)
            && SourceText.ValueEquals(other.SourceText)
            && SourceBrief.ValueEquals(other.SourceBrief)
            && Medium.ValueEquals(other.Medium)
            && Shape.ValueEquals(other.Shape)
            && Output.ValueEquals(other.Output)
            && Status.ValueEquals(other.Status)
            && EstimatedCredits.ValueEquals(other.EstimatedCredits)
            && ChargedCredits.ValueEquals(other.ChargedCredits)
            && Error.ValueEquals(other.Error)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(SourceType);
        hash.AddValue(SourceRef);
        hash.AddValue(SourceTitle);
        hash.AddValue(SourceText);
        hash.AddValue(SourceBrief);
        hash.AddValue(Medium);
        hash.AddValue(Shape);
        hash.AddValue(Output);
        hash.AddValue(Status);
        hash.AddValue(EstimatedCredits);
        hash.AddValue(ChargedCredits);
        hash.AddValue(Error);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
