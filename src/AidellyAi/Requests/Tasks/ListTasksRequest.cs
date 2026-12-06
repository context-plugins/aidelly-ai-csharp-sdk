using System;
using System.ComponentModel.DataAnnotations;
using AidellyAi.Core.Validation.Attributes;

namespace AidellyAi.Requests.Tasks;

/// <summary>
/// The inputs of the ListTasks operation.
/// </summary>
public sealed record ListTasksRequest
{
    /// <summary>
    /// Comma-separated task statuses to filter by (e.g., "todo,in_progress").
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// UUID of assignee to filter by.
    /// </summary>
    public Guid? Assignee { get; init; }

    /// <summary>
    /// When true, returns only tasks assigned to the caller (filters to open statuses).
    /// </summary>
    public bool Mine { get; init; } = false;

    /// <summary>
    /// When true, includes done and canceled tasks.
    /// </summary>
    public bool IncludeCompleted { get; init; } = false;

    /// <summary>
    /// Page size (1–200).
    /// </summary>
    [Minimum(1)]
    [Maximum(200)]
    public int Limit { get; init; } = 50;

    /// <summary>
    /// Pagination offset (≥ 0).
    /// </summary>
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
