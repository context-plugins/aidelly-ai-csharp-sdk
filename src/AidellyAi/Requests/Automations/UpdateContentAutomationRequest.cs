using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace AidellyAi.Requests.Automations;

/// <summary>
/// The inputs of the UpdateContentAutomation operation.
/// </summary>
public sealed record UpdateContentAutomationRequest
{
    public required Guid Id { get; init; }

    /// <summary>
    /// Required on all write endpoints. 1-255 printable ASCII characters (0x21-0x7E): letters, digits, and punctuation such as <c>-</c>, <c>_</c>, <c>.</c>, and <c>:</c> are allowed; spaces, control characters, and non-ASCII are not. Leading and trailing whitespace is trimmed. An invalid key returns 400 <c>PUBLIC_API_IDEMPOTENCY_KEY_INVALID</c>; a missing key returns 400 <c>PUBLIC_API_IDEMPOTENCY_REQUIRED</c>. Keys are scoped to the API key, method, and path.
    /// </summary>
    [StringLength(255, MinimumLength = 1)]
    [RegularExpression("^[\\x21-\\x7E]{1,255}$")]
    public required string IdempotencyKey { get; init; }

    /// <summary>
    /// Content automation rule. <c>trigger_type</c> defaults to <c>schedule</c>. Set it to <c>youtube_repurpose</c> to create a standing repurposing rule (#1891): put the whole definition in <c>source_config</c> as <c>{ source: { platform: "youtube", connectionId, channelId }, destinations: [{ platform, accountId }], skipHashtags: [], autoPublish: bool, aiOptimize: bool, includeImages: bool }</c>. <c>platforms</c>, <c>platform_account_ids</c>, <c>auto_approve</c> and <c>include_media</c> are then derived from <c>source_config</c> and any values sent for them are ignored.
    /// </summary>
    public required IReadOnlyDictionary<string, JsonElement> Body { get; init; }
}
