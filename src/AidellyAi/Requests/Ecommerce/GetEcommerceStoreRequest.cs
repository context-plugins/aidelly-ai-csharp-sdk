using System;

namespace AidellyAi.Requests.Ecommerce;

/// <summary>
/// The inputs of the GetEcommerceStore operation.
/// </summary>
public sealed record GetEcommerceStoreRequest
{
    public required Guid Id { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
