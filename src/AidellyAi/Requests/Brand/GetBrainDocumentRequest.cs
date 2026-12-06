using System;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Requests.Brand;

/// <summary>
/// The inputs of the GetBrainDocument operation.
/// </summary>
public sealed record GetBrainDocumentRequest
{
    public required Guid Id { get; init; }

    [Minimum(0)]
    public int Offset { get; init; } = 0;

    [Minimum(1)]
    [Maximum(20000)]
    public int MaxChars { get; init; } = 8000;

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
