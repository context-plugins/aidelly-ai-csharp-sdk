using System;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Requests.Accounts;

/// <summary>
/// The inputs of the ListPinterestBoards operation.
/// </summary>
public sealed record ListPinterestBoardsRequest
{
    [Minimum(1)]
    [Maximum(100)]
    public int PageSize { get; init; } = 50;

    public string? Bookmark { get; init; }

    /// <summary>
    /// Workspace ID (required for listing Pinterest boards).
    /// </summary>
    public required Guid XAidellyWorkspaceId { get; init; }

    /// <summary>
    /// Optional brand scope override for brand-compatible API keys.
    /// </summary>
    public string? XAidellyBrandId { get; init; }
}
