using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record QuietHours
{
    [JsonPropertyName("start")]
    [RegularExpression("^\\d{2}:\\d{2}$")]
    public required string Start
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("end")]
    [RegularExpression("^\\d{2}:\\d{2}$")]
    public required string End
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("timezone")]
    [StringLength(100, MinimumLength = 1)]
    public required string Timezone
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
