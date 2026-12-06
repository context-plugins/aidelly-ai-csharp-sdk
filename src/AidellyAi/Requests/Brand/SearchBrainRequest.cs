using System;
using System.ComponentModel.DataAnnotations;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Requests.Brand;

/// <summary>
/// The inputs of the SearchBrain operation.
/// </summary>
public sealed record SearchBrainRequest
{
    [MaxLength(500)]
    public string Q { get; init; } = "";

    public Scope Scope { get; init; } = Scope.All;

    [MaxLength(300)]
    public string? Types { get; init; }

    [Minimum(1)]
    [Maximum(50)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
