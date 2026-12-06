using System;
using System.ComponentModel.DataAnnotations;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Requests.Inbox;

/// <summary>
/// The inputs of the ListInboxLeads operation.
/// </summary>
public sealed record ListInboxLeadsRequest
{
    /// <summary>
    /// Only leads currently at this qualification stage.
    /// </summary>
    public Stage? Stage { get; init; }

    /// <summary>
    /// Only leads captured at or after this ISO-8601 date-time (with offset, e.g. <c>2026-10-01T00:00:00Z</c>).
    /// </summary>
    public DateTimeOffset? Since { get; init; }

    /// <summary>
    /// Page size, 1-100. Default 25.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int? Limit { get; init; }

    /// <summary>
    /// Opaque cursor from a previous response's <c>next_cursor</c>. Treat it as opaque; its encoding is not part of the contract. Omit to start at the first page.
    /// </summary>
    [MaxLength(512)]
    public string? Cursor { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }
}
