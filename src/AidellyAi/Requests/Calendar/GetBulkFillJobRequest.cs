using System;

namespace AidellyAi.Requests.Calendar;

/// <summary>
/// The inputs of the GetBulkFillJob operation.
/// </summary>
public sealed record GetBulkFillJobRequest
{
    public required Guid JobId { get; init; }
}
