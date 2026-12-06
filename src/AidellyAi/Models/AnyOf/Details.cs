using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models.AnyOf;

/// <summary>
/// Machine-readable error details object. Plan/feature gates use PlanLimitErrorDetails.
/// </summary>
[JsonConverter(typeof(DetailsConverter))]
public record Details
{
    private readonly Optional<PlanLimitErrorDetails> _planLimitErrorDetailsValue;

    private readonly Optional<IReadOnlyDictionary<string, JsonElement>> _mapOfJsonElementValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private Details(Optional<PlanLimitErrorDetails> planLimitErrorDetailsValue,
        Optional<IReadOnlyDictionary<string, JsonElement>> mapOfJsonElementValue,
        Optional<UnknownArm> unknownValue)
    {
        _planLimitErrorDetailsValue = planLimitErrorDetailsValue;
        _mapOfJsonElementValue = mapOfJsonElementValue;
        _unknownValue = unknownValue;
    }

    public static Details PlanLimitErrorDetails(PlanLimitErrorDetails value) =>
        new(Optional<PlanLimitErrorDetails>.Some(value), default, default);

    public static Details MapOfJsonElement(IReadOnlyDictionary<string, JsonElement> value) =>
        new(default, Optional<IReadOnlyDictionary<string, JsonElement>>.Some(value.ToOrdinalDictionary()), default);

    internal static Details Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetPlanLimitErrorDetails([NotNullWhen(true)] out PlanLimitErrorDetails? value) =>
        _planLimitErrorDetailsValue.TryGetValue(out value);

    public bool TryGetMapOfJsonElement([NotNullWhen(true)] out IReadOnlyDictionary<string, JsonElement>? value) =>
        _mapOfJsonElementValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator Details(PlanLimitErrorDetails value) => PlanLimitErrorDetails(value);

    public TResult Match<TResult>(Func<PlanLimitErrorDetails, TResult> onPlanLimitErrorDetails,
        Func<IReadOnlyDictionary<string, JsonElement>, TResult> onMapOfJsonElement,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetPlanLimitErrorDetails(out var planLimitErrorDetailsValue) => onPlanLimitErrorDetails(
                planLimitErrorDetailsValue),
            _ when TryGetMapOfJsonElement(out var mapOfJsonElementValue) => onMapOfJsonElement(mapOfJsonElementValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(Details)} holds no value.")
        };

    public void Match(Action<PlanLimitErrorDetails> onPlanLimitErrorDetails,
        Action<IReadOnlyDictionary<string, JsonElement>> onMapOfJsonElement,
        Action<JsonElement> otherwise)
    {
        if (TryGetPlanLimitErrorDetails(out var planLimitErrorDetailsValue)) onPlanLimitErrorDetails(
            planLimitErrorDetailsValue);
        else if (TryGetMapOfJsonElement(out var mapOfJsonElementValue)) onMapOfJsonElement(mapOfJsonElementValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(Details)} holds no value.");
    }

    public virtual bool Equals(Details? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetPlanLimitErrorDetails(out var value) => other.TryGetPlanLimitErrorDetails(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetMapOfJsonElement(out var value) => other.TryGetMapOfJsonElement(out var otherValue)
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

        if (TryGetPlanLimitErrorDetails(out var planLimitErrorDetailsValue))
        {
            hash.Add(0);
            hash.AddValue(planLimitErrorDetailsValue);
        }
        else if (TryGetMapOfJsonElement(out var mapOfJsonElementValue))
        {
            hash.Add(1);
            hash.AddValue(mapOfJsonElementValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class DetailsConverter : JsonConverter<Details>
{
    public override Details Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<PlanLimitErrorDetails>(root, options, out var planLimitErrorDetailsValue))
        {
            return Details.PlanLimitErrorDetails(planLimitErrorDetailsValue);
        }
        if (JsonSerializer.TryDeserialize<IReadOnlyDictionary<string, JsonElement>>(
            root,
            options,
            out var mapOfJsonElementValue))
        {
            return Details.MapOfJsonElement(mapOfJsonElementValue);
        }
        return Details.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, Details value, JsonSerializerOptions options)
    {
        if (value.TryGetPlanLimitErrorDetails(out var planLimitErrorDetailsValue))
        {
            JsonSerializer.Serialize(writer, planLimitErrorDetailsValue, options);
        }
        else if (value.TryGetMapOfJsonElement(out var mapOfJsonElementValue))
        {
            JsonSerializer.Serialize(writer, mapOfJsonElementValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(Details)} contains no valid value to serialize.");
        }
    }
}
