using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ActorTypeListActivity>))]
public sealed class ActorTypeListActivity : OpenStringEnum<ActorTypeListActivity>
{
    private ActorTypeListActivity(string value) : base(value)
    {
    }

    public static readonly ActorTypeListActivity User = new("user");

    public static readonly ActorTypeListActivity System = new("system");

    public static readonly ActorTypeListActivity Api = new("api");

    public static readonly ActorTypeListActivity Automation = new("automation");

    public TResult Match<TResult>(Func<TResult> onUser,
        Func<TResult> onSystem,
        Func<TResult> onApi,
        Func<TResult> onAutomation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == System => onSystem(),
            _ when this == Api => onApi(),
            _ when this == Automation => onAutomation(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onSystem, Action onApi, Action onAutomation, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == System) onSystem();
        else if (this == Api) onApi();
        else if (this == Automation) onAutomation();
        else otherwise(Value);
    }
}
