using System.ComponentModel.DataAnnotations;

namespace AidellyAi.Requests.Automations;

/// <summary>
/// The inputs of the ListContentAutomations operation.
/// </summary>
public sealed record ListContentAutomationsRequest
{
    /// <summary>
    /// Opaque cursor from a previous response's <c>next_cursor</c>. Treat it as opaque; its encoding is not part of the contract. Omit to start at the first page. When both <c>cursor</c> and offset-style parameters are sent, the cursor wins.
    /// </summary>
    [MaxLength(512)]
    public string? Cursor { get; init; }
}
