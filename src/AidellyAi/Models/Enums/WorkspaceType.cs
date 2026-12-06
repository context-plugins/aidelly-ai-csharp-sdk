using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<WorkspaceType>))]
public sealed class WorkspaceType : OpenStringEnum<WorkspaceType>
{
    private WorkspaceType(string value) : base(value)
    {
    }

    public static readonly WorkspaceType Traditional = new("traditional");

    public static readonly WorkspaceType Agentic = new("agentic");

    public TResult Match<TResult>(Func<TResult> onTraditional,
        Func<TResult> onAgentic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Traditional => onTraditional(),
            _ when this == Agentic => onAgentic(),
            _ => otherwise(Value)
        };

    public void Match(Action onTraditional, Action onAgentic, Action<string> otherwise)
    {
        if (this == Traditional) onTraditional();
        else if (this == Agentic) onAgentic();
        else otherwise(Value);
    }
}
