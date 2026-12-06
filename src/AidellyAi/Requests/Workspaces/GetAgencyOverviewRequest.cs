namespace AidellyAi.Requests.Workspaces;

/// <summary>
/// The inputs of the GetAgencyOverview operation.
/// </summary>
public sealed record GetAgencyOverviewRequest
{
    /// <summary>
    /// IANA timezone for day boundary calculation (e.g., America/New_York). Defaults to UTC.
    /// </summary>
    public string? Tz { get; init; }
}
