using System;
using AidellyAi.Models.Enums;

namespace AidellyAi.Requests.Brand;

/// <summary>
/// The inputs of the ListBrainDocuments operation.
/// </summary>
public sealed record ListBrainDocumentsRequest
{
    public DocumentType? DocumentType { get; init; }

    public StatusListBrainDocuments? Status { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
