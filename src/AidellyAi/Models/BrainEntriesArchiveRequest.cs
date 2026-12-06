using System.Text.Json.Serialization;

namespace AidellyAi.Models;

public record BrainEntriesArchiveRequest
{
    /// <summary>
    /// true archives the entry; false restores it.
    /// </summary>
    [JsonPropertyName("archived")]
    public required bool Archived { get; init; }
}
