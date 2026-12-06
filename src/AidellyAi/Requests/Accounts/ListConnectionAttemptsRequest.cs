using System;
using System.ComponentModel.DataAnnotations;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Requests.Accounts;

/// <summary>
/// The inputs of the ListConnectionAttempts operation.
/// </summary>
public sealed record ListConnectionAttemptsRequest
{
    /// <summary>
    /// Maximum attempts to return (newest first).
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 50;

    /// <summary>
    /// Return only attempts with this outcome.
    /// </summary>
    public Outcome? Outcome { get; init; }

    /// <summary>
    /// Opaque cursor from a previous response's <c>next_cursor</c>. Treat it as opaque; its encoding is not part of the contract. Omit to start at the first page. When both <c>cursor</c> and offset-style parameters are sent, the cursor wins.
    /// </summary>
    [MaxLength(512)]
    public string? Cursor { get; init; }

    /// <summary>
    /// Workspace ID (required for listing connection attempts).
    /// </summary>
    public required Guid XAidellyWorkspaceId { get; init; }

    /// <summary>
    /// Optional brand scope override for brand-compatible API keys.
    /// </summary>
    public string? XAidellyBrandId { get; init; }
}
