using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Validation;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Models;

public record BrainDocumentsRequest
{
    /// <summary>
    /// Document text. Supply exactly one of text or source_url.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    [StringLength(50000, MinimumLength = 1)]
    public string? Text { get; init; }

    /// <summary>
    /// Public http(s) URL of a PDF, DOCX, TXT or Markdown file (10 MB max). Web pages (HTML) are not accepted; send their text as text instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_url")]
    [MaxLength(2048)]
    [Format(FormatKind.Uri)]
    public string? SourceUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    [StringLength(200, MinimumLength = 1)]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    [MaxLength(2000)]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("document_type")]
    public DocumentTypeVariantQhcmno? DocumentType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    [MaxLength(20)]
    public IReadOnlyList<string>? Tags { get; init; }

    public virtual bool Equals(BrainDocumentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Text.ValueEquals(other.Text)
            && SourceUrl.ValueEquals(other.SourceUrl)
            && Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && DocumentType.ValueEquals(other.DocumentType)
            && Tags.ValueEquals(other.Tags);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Text);
        hash.AddValue(SourceUrl);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(DocumentType);
        hash.AddValue(Tags);

        return hash.ToHashCode();
    }
}
