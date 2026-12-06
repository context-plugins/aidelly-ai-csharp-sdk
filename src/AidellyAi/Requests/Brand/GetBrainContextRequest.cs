using System;
using System.ComponentModel.DataAnnotations;
using AidellyAi.Models.Enums;

namespace AidellyAi.Requests.Brand;

/// <summary>
/// The inputs of the GetBrainContext operation.
/// </summary>
public sealed record GetBrainContextRequest
{
    [MaxLength(1000)]
    public string? Topic { get; init; }

    [MaxLength(40)]
    public string? Platform { get; init; }

    public Purpose Purpose { get; init; } = Purpose.Mcp;

    public int? TokenBudget { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
