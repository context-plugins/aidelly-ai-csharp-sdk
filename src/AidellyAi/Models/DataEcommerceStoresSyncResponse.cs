using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record DataEcommerceStoresSyncResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sync_job_id")]
    public Guid? SyncJobId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
