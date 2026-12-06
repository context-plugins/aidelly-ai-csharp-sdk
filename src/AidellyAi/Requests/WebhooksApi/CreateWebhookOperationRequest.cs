using System;
using System.ComponentModel.DataAnnotations;
using AidellyAi.Models;

namespace AidellyAi.Requests.WebhooksApi;

/// <summary>
/// The inputs of the CreateWebhook operation.
/// </summary>
public sealed record CreateWebhookOperationRequest
{
    /// <summary>
    /// Required on all write endpoints. 1-255 printable ASCII characters (0x21-0x7E): letters, digits, and punctuation such as <c>-</c>, <c>_</c>, <c>.</c>, and <c>:</c> are allowed; spaces, control characters, and non-ASCII are not. Leading and trailing whitespace is trimmed. An invalid key returns 400 <c>PUBLIC_API_IDEMPOTENCY_KEY_INVALID</c>; a missing key returns 400 <c>PUBLIC_API_IDEMPOTENCY_REQUIRED</c>. Keys are scoped to the API key, method, and path.
    /// </summary>
    [StringLength(255, MinimumLength = 1)]
    [RegularExpression("^[\\x21-\\x7E]{1,255}$")]
    public required string IdempotencyKey { get; init; }

    /// <summary>
    /// Optional workspace scope override for workspace-compatible API keys.
    /// </summary>
    public Guid? XAidellyWorkspaceId { get; init; }

    /// <summary>
    /// Optional brand scope override for brand-compatible API keys.
    /// </summary>
    public string? XAidellyBrandId { get; init; }

    public required CreateWebhookRequest Body { get; init; }
}
