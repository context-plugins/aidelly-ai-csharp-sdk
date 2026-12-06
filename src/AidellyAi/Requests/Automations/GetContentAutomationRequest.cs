using System;

namespace AidellyAi.Requests.Automations;

/// <summary>
/// The inputs of the GetContentAutomation operation.
/// </summary>
public sealed record GetContentAutomationRequest
{
    public required Guid Id { get; init; }
}
