using System;
using System.ComponentModel.DataAnnotations;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Requests.ViralTrends;

/// <summary>
/// The inputs of the ListViralTrends operation.
/// </summary>
public sealed record ListViralTrendsRequest
{
    public StatusAidellyPublicViralTrendsApi? Status { get; init; }

    [Minimum(1)]
    [Maximum(200)]
    public int Limit { get; init; } = 60;

    [Minimum(0)]
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Opaque cursor from a previous response's <c>next_cursor</c>. Treat it as opaque; its encoding is not part of the contract. Omit to start at the first page. When both <c>cursor</c> and offset-style parameters are sent, the cursor wins.
    /// </summary>
    [MaxLength(512)]
    public string? Cursor { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
