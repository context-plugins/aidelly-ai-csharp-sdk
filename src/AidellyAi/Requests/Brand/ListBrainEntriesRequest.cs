using System;
using System.ComponentModel.DataAnnotations;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Requests.Brand;

/// <summary>
/// The inputs of the ListBrainEntries operation.
/// </summary>
public sealed record ListBrainEntriesRequest
{
    public ScopeListBrainEntries Scope { get; init; } = ScopeListBrainEntries.Workspace;

    public Status Status { get; init; } = Status.Active;

    [MaxLength(300)]
    public string? Types { get; init; }

    [MaxLength(100)]
    public string? Q { get; init; }

    [MaxLength(500)]
    public string? Cursor { get; init; }

    [Minimum(1)]
    [Maximum(50)]
    public int Limit { get; init; } = 20;

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
