using System;
using System.ComponentModel.DataAnnotations;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Requests.WebhooksApi;

/// <summary>
/// The inputs of the ListWebhookDeliveries operation.
/// </summary>
public sealed record ListWebhookDeliveriesRequest
{
    public required Guid Id { get; init; }

    public StatusAidellyPublicWebhooksApi? Status { get; init; }

    /// <summary>
    /// Page size. Use <c>cursor</c> to page beyond this many results.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 25;

    /// <summary>
    /// Opaque cursor from a previous response's <c>next_cursor</c>. Omit to start at the first page.
    /// </summary>
    [MaxLength(512)]
    public string? Cursor { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
