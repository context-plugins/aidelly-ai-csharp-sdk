using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

/// <summary>
/// Type of actor that performed the action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActorType>))]
public sealed class ActorType : OpenStringEnum<ActorType>
{
    private ActorType(string value) : base(value)
    {
    }

    public static readonly ActorType User = new("user");

    public static readonly ActorType System = new("system");

    public static readonly ActorType Api = new("api");

    public static readonly ActorType Automation = new("automation");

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
