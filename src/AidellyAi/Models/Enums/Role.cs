using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Role>))]
public sealed class Role : OpenStringEnum<Role>
{
    private Role(string value) : base(value)
    {
    }

    public static readonly Role Owner = new("owner");

    public static readonly Role Admin = new("admin");

    public static readonly Role Member = new("member");

    public static readonly Role Client = new("client");

    public TResult Match<TResult>(Func<TResult> onOwner,
        Func<TResult> onAdmin,
        Func<TResult> onMember,
        Func<TResult> onClient,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Owner => onOwner(),
            _ when this == Admin => onAdmin(),
            _ when this == Member => onMember(),
            _ when this == Client => onClient(),
            _ => otherwise(Value)
        };

    public void Match(Action onOwner, Action onAdmin, Action onMember, Action onClient, Action<string> otherwise)
    {
        if (this == Owner) onOwner();
        else if (this == Admin) onAdmin();
        else if (this == Member) onMember();
        else if (this == Client) onClient();
        else otherwise(Value);
    }
}
