using System;
using System.ComponentModel.DataAnnotations;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Requests.Posts;

/// <summary>
/// The inputs of the ListPostComments operation.
/// </summary>
public sealed record ListPostCommentsRequest
{
    public required Guid Id { get; init; }

    /// <summary>
    /// Page size (1-100, default 50)
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 50;

    /// <summary>
    /// Opaque cursor from a previous response's <c>next_cursor</c>
    /// </summary>
    [MaxLength(512)]
    public string? Cursor { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
