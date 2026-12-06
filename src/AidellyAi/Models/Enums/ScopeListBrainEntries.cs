using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ScopeListBrainEntries>))]
public sealed class ScopeListBrainEntries : OpenStringEnum<ScopeListBrainEntries>
{
    private ScopeListBrainEntries(string value) : base(value)
    {
    }

    public static readonly ScopeListBrainEntries Workspace = new("workspace");

    public static readonly ScopeListBrainEntries Agency = new("agency");

    public TResult Match<TResult>(Func<TResult> onWorkspace, Func<TResult> onAgency, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Workspace => onWorkspace(),
            _ when this == Agency => onAgency(),
            _ => otherwise(Value)
        };

    public void Match(Action onWorkspace, Action onAgency, Action<string> otherwise)
    {
        if (this == Workspace) onWorkspace();
        else if (this == Agency) onAgency();
        else otherwise(Value);
    }
}
