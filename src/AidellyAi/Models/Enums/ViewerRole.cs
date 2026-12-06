using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ViewerRole>))]
public sealed class ViewerRole : OpenStringEnum<ViewerRole>
{
    private ViewerRole(string value) : base(value)
    {
    }

    public static readonly ViewerRole Owner = new("owner");

    public static readonly ViewerRole Admin = new("admin");

    public static readonly ViewerRole Member = new("member");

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
