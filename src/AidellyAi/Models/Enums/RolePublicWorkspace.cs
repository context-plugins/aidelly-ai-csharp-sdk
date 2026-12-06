using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Caller's role in this workspace. <c>owner</c> is the billing owner;
/// <c>admin</c> can manage members and approve posts; <c>member</c> can author
/// posts but may require approval before they publish.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RolePublicWorkspace>))]
public sealed class RolePublicWorkspace : OpenStringEnum<RolePublicWorkspace>
{
    private RolePublicWorkspace(string value) : base(value)
    {
    }

    public static readonly RolePublicWorkspace Owner = new("owner");

    public static readonly RolePublicWorkspace Admin = new("admin");

    public static readonly RolePublicWorkspace Member = new("member");

    public TResult Match<TResult>(Func<TResult> onOwner,
        Func<TResult> onAdmin,
        Func<TResult> onMember,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Owner => onOwner(),
            _ when this == Admin => onAdmin(),
            _ when this == Member => onMember(),
            _ => otherwise(Value)
        };

    public void Match(Action onOwner, Action onAdmin, Action onMember, Action<string> otherwise)
    {
        if (this == Owner) onOwner();
        else if (this == Admin) onAdmin();
        else if (this == Member) onMember();
        else otherwise(Value);
    }
}
