using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<KindAidellyPublicWorkspacesApi>))]
public sealed class KindAidellyPublicWorkspacesApi : OpenStringEnum<KindAidellyPublicWorkspacesApi>
{
    private KindAidellyPublicWorkspacesApi(string value) : base(value)
    {
    }

    public static readonly KindAidellyPublicWorkspacesApi Own = new("own");

    public static readonly KindAidellyPublicWorkspacesApi Client = new("client");

    public TResult Match<TResult>(Func<TResult> onOwn, Func<TResult> onClient, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Own => onOwn(),
            _ when this == Client => onClient(),
            _ => otherwise(Value)
        };

    public void Match(Action onOwn, Action onClient, Action<string> otherwise)
    {
        if (this == Own) onOwn();
        else if (this == Client) onClient();
        else otherwise(Value);
    }
}
