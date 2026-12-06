using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Models;

namespace AidellyAi.Models;

public record WorkspacesInvitationsRequestRevokeWorkspaceInvitation
{
    [JsonPropertyName("invitation_id")]
    public required Guid InvitationId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
