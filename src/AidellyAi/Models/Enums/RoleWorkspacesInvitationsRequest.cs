using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RoleWorkspacesInvitationsRequest>))]
public sealed class RoleWorkspacesInvitationsRequest : OpenStringEnum<RoleWorkspacesInvitationsRequest>
{
    private RoleWorkspacesInvitationsRequest(string value) : base(value)
    {
    }

    public static readonly RoleWorkspacesInvitationsRequest Admin = new("admin");

    public static readonly RoleWorkspacesInvitationsRequest Member = new("member");

    public static readonly RoleWorkspacesInvitationsRequest Client = new("client");

    public TResult Match<TResult>(Func<TResult> onAdmin,
        Func<TResult> onMember,
        Func<TResult> onClient,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Admin => onAdmin(),
            _ when this == Member => onMember(),
            _ when this == Client => onClient(),
            _ => otherwise(Value)
        };

    public void Match(Action onAdmin, Action onMember, Action onClient, Action<string> otherwise)
    {
        if (this == Admin) onAdmin();
        else if (this == Member) onMember();
        else if (this == Client) onClient();
        else otherwise(Value);
    }
}
