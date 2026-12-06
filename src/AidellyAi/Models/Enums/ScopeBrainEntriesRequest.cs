using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Target Brain. workspace (default) saves memory-backed knowledge to the selected workspace. agency saves to the agency Brain shared with the agency's client workspaces; it needs the agency owner, or Agency Team staff with manage_agency_brain, on the Agency plan. Agency entries have no memory_id; use entry.id.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScopeBrainEntriesRequest>))]
public sealed class ScopeBrainEntriesRequest : OpenStringEnum<ScopeBrainEntriesRequest>
{
    private ScopeBrainEntriesRequest(string value) : base(value)
    {
    }

    public static readonly ScopeBrainEntriesRequest Workspace = new("workspace");

    public static readonly ScopeBrainEntriesRequest Agency = new("agency");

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
