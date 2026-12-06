using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Scope>))]
public sealed class Scope : OpenStringEnum<Scope>
{
    private Scope(string value) : base(value)
    {
    }

    public static readonly Scope Workspace = new("workspace");

    public static readonly Scope Agency = new("agency");

    public static readonly Scope All = new("all");

    public TResult Match<TResult>(Func<TResult> onWorkspace,
        Func<TResult> onAgency,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Workspace => onWorkspace(),
            _ when this == Agency => onAgency(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onWorkspace, Action onAgency, Action onAll, Action<string> otherwise)
    {
        if (this == Workspace) onWorkspace();
        else if (this == Agency) onAgency();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
