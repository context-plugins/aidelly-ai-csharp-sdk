using System;
using System.Text.Json.Serialization;
using AidellyAi.Core.Enum;

namespace AidellyAi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Voice = new("voice");

    public static readonly TypeEnum Audience = new("audience");

    public static readonly TypeEnum Offer = new("offer");

    public static readonly TypeEnum Proof = new("proof");

    public static readonly TypeEnum Story = new("story");

    public static readonly TypeEnum Belief = new("belief");

    public static readonly TypeEnum Pillar = new("pillar");

    public static readonly TypeEnum Lesson = new("lesson");

    public static readonly TypeEnum Fact = new("fact");

    public TResult Match<TResult>(Func<TResult> onVoice,
        Func<TResult> onAudience,
        Func<TResult> onOffer,
        Func<TResult> onProof,
        Func<TResult> onStory,
        Func<TResult> onBelief,
        Func<TResult> onPillar,
        Func<TResult> onLesson,
        Func<TResult> onFact,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Voice => onVoice(),
            _ when this == Audience => onAudience(),
            _ when this == Offer => onOffer(),
            _ when this == Proof => onProof(),
            _ when this == Story => onStory(),
            _ when this == Belief => onBelief(),
            _ when this == Pillar => onPillar(),
            _ when this == Lesson => onLesson(),
            _ when this == Fact => onFact(),
            _ => otherwise(Value)
        };

    public void Match(Action onVoice,
        Action onAudience,
        Action onOffer,
        Action onProof,
        Action onStory,
        Action onBelief,
        Action onPillar,
        Action onLesson,
        Action onFact,
        Action<string> otherwise)
    {
        if (this == Voice) onVoice();
        else if (this == Audience) onAudience();
        else if (this == Offer) onOffer();
        else if (this == Proof) onProof();
        else if (this == Story) onStory();
        else if (this == Belief) onBelief();
        else if (this == Pillar) onPillar();
        else if (this == Lesson) onLesson();
        else if (this == Fact) onFact();
        else otherwise(Value);
    }
}
