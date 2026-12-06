using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models.AnyOf;

[JsonConverter(typeof(MediumContentAnyOfConverter))]
public record MediumContentAnyOf
{
    private readonly Optional<Medium> _mediumValue;

    private readonly Optional<MediumContent> _mediumContentValue;

    private readonly Optional<MediumContentWithOptionalReadUrl> _mediumContentWithOptionalReadUrlValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private MediumContentAnyOf(Optional<Medium> mediumValue,
        Optional<MediumContent> mediumContentValue,
        Optional<MediumContentWithOptionalReadUrl> mediumContentWithOptionalReadUrlValue,
        Optional<UnknownArm> unknownValue)
    {
        _mediumValue = mediumValue;
        _mediumContentValue = mediumContentValue;
        _mediumContentWithOptionalReadUrlValue = mediumContentWithOptionalReadUrlValue;
        _unknownValue = unknownValue;
    }

    public static MediumContentAnyOf Medium(Medium value) =>
        new(Optional<Medium>.Some(value), default, default, default);

    public static MediumContentAnyOf MediumContent(MediumContent value) =>
        new(default, Optional<MediumContent>.Some(value), default, default);

    public static MediumContentAnyOf MediumContentWithOptionalReadUrl(MediumContentWithOptionalReadUrl value) =>
        new(default, default, Optional<MediumContentWithOptionalReadUrl>.Some(value), default);

    internal static MediumContentAnyOf Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetMedium([NotNullWhen(true)] out Medium? value) => _mediumValue.TryGetValue(out value);

    public bool TryGetMediumContent([NotNullWhen(true)] out MediumContent? value) =>
        _mediumContentValue.TryGetValue(out value);

    public bool TryGetMediumContentWithOptionalReadUrl([NotNullWhen(true)] out MediumContentWithOptionalReadUrl? value) =>
        _mediumContentWithOptionalReadUrlValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator MediumContentAnyOf(Medium value) => Medium(value);

    public static implicit operator MediumContentAnyOf(MediumContent value) => MediumContent(value);

    public static implicit operator MediumContentAnyOf(MediumContentWithOptionalReadUrl value) =>
        MediumContentWithOptionalReadUrl(value);

    public TResult Match<TResult>(Func<Medium, TResult> onMedium,
        Func<MediumContent, TResult> onMediumContent,
        Func<MediumContentWithOptionalReadUrl, TResult> onMediumContentWithOptionalReadUrl,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetMedium(out var mediumValue) => onMedium(mediumValue),
            _ when TryGetMediumContent(out var mediumContentValue) => onMediumContent(mediumContentValue),
            _ when TryGetMediumContentWithOptionalReadUrl(
                out var mediumContentWithOptionalReadUrlValue) => onMediumContentWithOptionalReadUrl(
                mediumContentWithOptionalReadUrlValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(MediumContentAnyOf)} holds no value.")
        };

    public void Match(Action<Medium> onMedium,
        Action<MediumContent> onMediumContent,
        Action<MediumContentWithOptionalReadUrl> onMediumContentWithOptionalReadUrl,
        Action<JsonElement> otherwise)
    {
        if (TryGetMedium(out var mediumValue)) onMedium(mediumValue);
        else if (TryGetMediumContent(out var mediumContentValue)) onMediumContent(mediumContentValue);
        else if (TryGetMediumContentWithOptionalReadUrl(
            out var mediumContentWithOptionalReadUrlValue)) onMediumContentWithOptionalReadUrl(
            mediumContentWithOptionalReadUrlValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(MediumContentAnyOf)} holds no value.");
    }

    public virtual bool Equals(MediumContentAnyOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetMedium(out var value) => other.TryGetMedium(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMediumContent(out var value) => other.TryGetMediumContent(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMediumContentWithOptionalReadUrl(
                out var value) => other.TryGetMediumContentWithOptionalReadUrl(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetMedium(out var mediumValue))
        {
            hash.Add(0);
            hash.AddValue(mediumValue);
        }
        else if (TryGetMediumContent(out var mediumContentValue))
        {
            hash.Add(1);
            hash.AddValue(mediumContentValue);
        }
        else if (TryGetMediumContentWithOptionalReadUrl(out var mediumContentWithOptionalReadUrlValue))
        {
            hash.Add(2);
            hash.AddValue(mediumContentWithOptionalReadUrlValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class MediumContentAnyOfConverter : JsonConverter<MediumContentAnyOf>
{
    public override MediumContentAnyOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Medium>(root, options, out var mediumValue))
        {
            return MediumContentAnyOf.Medium(mediumValue);
        }
        if (JsonSerializer.TryDeserialize<MediumContent>(root, options, out var mediumContentValue))
        {
            return MediumContentAnyOf.MediumContent(mediumContentValue);
        }
        if (JsonSerializer.TryDeserialize<MediumContentWithOptionalReadUrl>(
            root,
            options,
            out var mediumContentWithOptionalReadUrlValue))
        {
            return MediumContentAnyOf.MediumContentWithOptionalReadUrl(mediumContentWithOptionalReadUrlValue);
        }
        return MediumContentAnyOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, MediumContentAnyOf value, JsonSerializerOptions options)
    {
        if (value.TryGetMedium(out var mediumValue))
        {
            JsonSerializer.Serialize(writer, mediumValue, options);
        }
        else if (value.TryGetMediumContent(out var mediumContentValue))
        {
            JsonSerializer.Serialize(writer, mediumContentValue, options);
        }
        else if (value.TryGetMediumContentWithOptionalReadUrl(out var mediumContentWithOptionalReadUrlValue))
        {
            JsonSerializer.Serialize(writer, mediumContentWithOptionalReadUrlValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(MediumContentAnyOf)} contains no valid value to serialize.");
        }
    }
}
