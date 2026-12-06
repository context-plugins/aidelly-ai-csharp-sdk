using System;

namespace AidellyAi.Requests.Accounts;

/// <summary>
/// The inputs of the ListAccounts operation.
/// </summary>
public sealed record ListAccountsRequest
{
    /// <summary>
    /// Workspace ID (required for listing postable accounts).
    /// </summary>
    public required Guid XAidellyWorkspaceId { get; init; }

    /// <summary>
    /// Optional brand scope override for brand-compatible API keys.
    /// </summary>
    public string? XAidellyBrandId { get; init; }
}
