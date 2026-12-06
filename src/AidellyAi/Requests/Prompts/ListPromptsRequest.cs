using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Requests.Prompts;

/// <summary>
/// The inputs of the ListPrompts operation.
/// </summary>
public sealed record ListPromptsRequest
{
    [Minimum(1)]
    [Maximum(50)]
    public int Limit { get; init; } = 20;

    public string? Cursor { get; init; }
}
