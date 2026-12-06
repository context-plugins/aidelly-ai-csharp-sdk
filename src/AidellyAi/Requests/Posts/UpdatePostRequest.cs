using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace AidellyAi.Requests.Posts;

/// <summary>
/// The inputs of the UpdatePost operation.
/// </summary>
public sealed record UpdatePostRequest
{
    public required Guid Id { get; init; }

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

    public required IReadOnlyDictionary<string, JsonElement> Body { get; init; }
}
