using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Validation;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record CreatePhotoRequest
{
    /// <summary>
    /// Workspace ID for this operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspace_id")]
    public Guid? WorkspaceId { get; init; }

    /// <summary>
    /// Currently only google_business is supported.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("platform")]
    public string Platform { get; private init; } = "google_business";

    /// <summary>
    /// For <c>google_business</c>, the location resource name to upload to —
    /// either fully-qualified <c>accounts/{accountId}/locations/{locationId}</c>
    /// or the relative <c>locations/{locationId}</c> form. If omitted, the
    /// workspace's default location is used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_id")]
    public string? AccountId { get; init; }

    /// <summary>
    /// Public URL of the image to upload. Must be reachable by Google's
    /// servers. Use a <c>read_url</c> returned by <c>POST /media/upload-url</c> for
    /// files stored in Aidelly.
    /// </summary>
    [JsonPropertyName("source_url")]
    [Format(FormatKind.Uri)]
    public required string SourceUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Where the photo lands on the location's listing. <c>PROFILE</c>,
    /// <c>LOGO</c>, and <c>COVER</c> replace the existing identity photos; the
    /// rest append to the gallery.
    /// </summary>
    [JsonPropertyName("category")]
    public required Category Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional caption associated with the photo on Google's side.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(500)]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, JsonElement>? Metadata
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    public virtual bool Equals(CreatePhotoRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return WorkspaceId.ValueEquals(other.WorkspaceId)
            && Platform.ValueEquals(other.Platform)
            && AccountId.ValueEquals(other.AccountId)
            && SourceUrl.ValueEquals(other.SourceUrl)
            && Category.ValueEquals(other.Category)
            && Description.ValueEquals(other.Description)
            && Metadata.ValueEquals(other.Metadata);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(WorkspaceId);
        hash.AddValue(Platform);
        hash.AddValue(AccountId);
        hash.AddValue(SourceUrl);
        hash.AddValue(Category);
        hash.AddValue(Description);
        hash.AddValue(Metadata);

        return hash.ToHashCode();
    }
}
