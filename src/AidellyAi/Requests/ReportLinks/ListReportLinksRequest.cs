using System;
using System.ComponentModel.DataAnnotations;
using AidellyAi.Core.Validation.Attributes;
using AidellyAi.Models.Enums;

namespace AidellyAi.Requests.ReportLinks;

/// <summary>
/// The inputs of the ListReportLinks operation.
/// </summary>
public sealed record ListReportLinksRequest
{
    /// <summary>
    /// Filter by share link mode (snapshot or live)
    /// </summary>
    public ModeAidellyPublicReportLinksApi? Mode { get; init; }

    /// <summary>
    /// Maximum number of report links to return
    /// </summary>
    [Minimum(1)]
    [Maximum(200)]
    public int Limit { get; init; } = 50;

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
