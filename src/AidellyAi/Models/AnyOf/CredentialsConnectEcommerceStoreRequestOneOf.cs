using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AidellyAi.Core.Extensions;
using AidellyAi.Core.Models;

namespace AidellyAi.Models.AnyOf;

[JsonConverter(typeof(CredentialsConnectEcommerceStoreRequestOneOfConverter))]
public record CredentialsConnectEcommerceStoreRequestOneOf
{
    private readonly Optional<Credentials> _credentialsValue;

    private readonly Optional<CredentialsConnectEcommerceStoreRequestWithConsumerKey> _credentialsConnectEcommerceStoreRequestWithConsumerKeyValue;

    private readonly Optional<CredentialsConnectEcommerceStoreRequest> _credentialsConnectEcommerceStoreRequestValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private CredentialsConnectEcommerceStoreRequestOneOf(Optional<Credentials> credentialsValue,
        Optional<CredentialsConnectEcommerceStoreRequestWithConsumerKey> credentialsConnectEcommerceStoreRequestWithConsumerKeyValue,
        Optional<CredentialsConnectEcommerceStoreRequest> credentialsConnectEcommerceStoreRequestValue,
        Optional<UnknownArm> unknownValue)
    {
        _credentialsValue = credentialsValue;
        _credentialsConnectEcommerceStoreRequestWithConsumerKeyValue =
            credentialsConnectEcommerceStoreRequestWithConsumerKeyValue;
        _credentialsConnectEcommerceStoreRequestValue = credentialsConnectEcommerceStoreRequestValue;
        _unknownValue = unknownValue;
    }

    public static CredentialsConnectEcommerceStoreRequestOneOf Credentials(Credentials value) =>
        new(Optional<Credentials>.Some(value), default, default, default);

    public static CredentialsConnectEcommerceStoreRequestOneOf CredentialsConnectEcommerceStoreRequestWithConsumerKey(CredentialsConnectEcommerceStoreRequestWithConsumerKey value) =>
        new(default, Optional<CredentialsConnectEcommerceStoreRequestWithConsumerKey>.Some(value), default, default);

    public static CredentialsConnectEcommerceStoreRequestOneOf CredentialsConnectEcommerceStoreRequest(CredentialsConnectEcommerceStoreRequest value) =>
        new(default, default, Optional<CredentialsConnectEcommerceStoreRequest>.Some(value), default);

    internal static CredentialsConnectEcommerceStoreRequestOneOf Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetCredentials([NotNullWhen(true)] out Credentials? value) =>
        _credentialsValue.TryGetValue(out value);

    public bool TryGetCredentialsConnectEcommerceStoreRequestWithConsumerKey([NotNullWhen(true)] out CredentialsConnectEcommerceStoreRequestWithConsumerKey? value) =>
        _credentialsConnectEcommerceStoreRequestWithConsumerKeyValue.TryGetValue(out value);

    public bool TryGetCredentialsConnectEcommerceStoreRequest([NotNullWhen(true)] out CredentialsConnectEcommerceStoreRequest? value) =>
        _credentialsConnectEcommerceStoreRequestValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator CredentialsConnectEcommerceStoreRequestOneOf(Credentials value) =>
        Credentials(value);

    public static implicit operator CredentialsConnectEcommerceStoreRequestOneOf(CredentialsConnectEcommerceStoreRequestWithConsumerKey value) =>
        CredentialsConnectEcommerceStoreRequestWithConsumerKey(value);

    public static implicit operator CredentialsConnectEcommerceStoreRequestOneOf(CredentialsConnectEcommerceStoreRequest value) =>
        CredentialsConnectEcommerceStoreRequest(value);

    public TResult Match<TResult>(Func<Credentials, TResult> onCredentials,
        Func<CredentialsConnectEcommerceStoreRequestWithConsumerKey, TResult> onCredentialsConnectEcommerceStoreRequestWithConsumerKey,
        Func<CredentialsConnectEcommerceStoreRequest, TResult> onCredentialsConnectEcommerceStoreRequest,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetCredentials(out var credentialsValue) => onCredentials(credentialsValue),
            _ when TryGetCredentialsConnectEcommerceStoreRequestWithConsumerKey(
                out var credentialsConnectEcommerceStoreRequestWithConsumerKeyValue) => onCredentialsConnectEcommerceStoreRequestWithConsumerKey(
                credentialsConnectEcommerceStoreRequestWithConsumerKeyValue),
            _ when TryGetCredentialsConnectEcommerceStoreRequest(
                out var credentialsConnectEcommerceStoreRequestValue) => onCredentialsConnectEcommerceStoreRequest(
                credentialsConnectEcommerceStoreRequestValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(CredentialsConnectEcommerceStoreRequestOneOf)} holds no value.")
        };

    public void Match(Action<Credentials> onCredentials,
        Action<CredentialsConnectEcommerceStoreRequestWithConsumerKey> onCredentialsConnectEcommerceStoreRequestWithConsumerKey,
        Action<CredentialsConnectEcommerceStoreRequest> onCredentialsConnectEcommerceStoreRequest,
        Action<JsonElement> otherwise)
    {
        if (TryGetCredentials(out var credentialsValue)) onCredentials(credentialsValue);
        else if (TryGetCredentialsConnectEcommerceStoreRequestWithConsumerKey(
            out var credentialsConnectEcommerceStoreRequestWithConsumerKeyValue)) onCredentialsConnectEcommerceStoreRequestWithConsumerKey(
            credentialsConnectEcommerceStoreRequestWithConsumerKeyValue);
        else if (TryGetCredentialsConnectEcommerceStoreRequest(
            out var credentialsConnectEcommerceStoreRequestValue)) onCredentialsConnectEcommerceStoreRequest(
            credentialsConnectEcommerceStoreRequestValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(CredentialsConnectEcommerceStoreRequestOneOf)} holds no value.");
    }

    public virtual bool Equals(CredentialsConnectEcommerceStoreRequestOneOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetCredentials(out var value) => other.TryGetCredentials(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCredentialsConnectEcommerceStoreRequestWithConsumerKey(
                out var value) => other.TryGetCredentialsConnectEcommerceStoreRequestWithConsumerKey(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetCredentialsConnectEcommerceStoreRequest(
                out var value) => other.TryGetCredentialsConnectEcommerceStoreRequest(out var otherValue)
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

        if (TryGetCredentials(out var credentialsValue))
        {
            hash.Add(0);
            hash.AddValue(credentialsValue);
        }
        else if (TryGetCredentialsConnectEcommerceStoreRequestWithConsumerKey(
            out var credentialsConnectEcommerceStoreRequestWithConsumerKeyValue))
        {
            hash.Add(1);
            hash.AddValue(credentialsConnectEcommerceStoreRequestWithConsumerKeyValue);
        }
        else if (TryGetCredentialsConnectEcommerceStoreRequest(out var credentialsConnectEcommerceStoreRequestValue))
        {
            hash.Add(2);
            hash.AddValue(credentialsConnectEcommerceStoreRequestValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class CredentialsConnectEcommerceStoreRequestOneOfConverter : JsonConverter<CredentialsConnectEcommerceStoreRequestOneOf>
{
    public override CredentialsConnectEcommerceStoreRequestOneOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Credentials>(root, options, out var credentialsValue))
        {
            return CredentialsConnectEcommerceStoreRequestOneOf.Credentials(credentialsValue);
        }
        if (JsonSerializer.TryDeserialize<CredentialsConnectEcommerceStoreRequestWithConsumerKey>(
            root,
            options,
            out var credentialsConnectEcommerceStoreRequestWithConsumerKeyValue))
        {
            return CredentialsConnectEcommerceStoreRequestOneOf.CredentialsConnectEcommerceStoreRequestWithConsumerKey(
                credentialsConnectEcommerceStoreRequestWithConsumerKeyValue);
        }
        if (JsonSerializer.TryDeserialize<CredentialsConnectEcommerceStoreRequest>(
            root,
            options,
            out var credentialsConnectEcommerceStoreRequestValue))
        {
            return CredentialsConnectEcommerceStoreRequestOneOf.CredentialsConnectEcommerceStoreRequest(
                credentialsConnectEcommerceStoreRequestValue);
        }
        return CredentialsConnectEcommerceStoreRequestOneOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        CredentialsConnectEcommerceStoreRequestOneOf value,
        JsonSerializerOptions options)
    {
        if (value.TryGetCredentials(out var credentialsValue))
        {
            JsonSerializer.Serialize(writer, credentialsValue, options);
        }
        else if (value.TryGetCredentialsConnectEcommerceStoreRequestWithConsumerKey(
            out var credentialsConnectEcommerceStoreRequestWithConsumerKeyValue))
        {
            JsonSerializer.Serialize(writer, credentialsConnectEcommerceStoreRequestWithConsumerKeyValue, options);
        }
        else if (value.TryGetCredentialsConnectEcommerceStoreRequest(
            out var credentialsConnectEcommerceStoreRequestValue))
        {
            JsonSerializer.Serialize(writer, credentialsConnectEcommerceStoreRequestValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(CredentialsConnectEcommerceStoreRequestOneOf)} contains no valid value to serialize.");
        }
    }
}
