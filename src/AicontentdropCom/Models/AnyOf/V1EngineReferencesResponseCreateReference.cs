using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models.AnyOf;

[JsonConverter(typeof(V1EngineReferencesResponseCreateReferenceConverter))]
public record V1EngineReferencesResponseCreateReference
{
    private readonly Optional<ReferenceError> _referenceErrorValue;

    private readonly Optional<Error> _errorValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V1EngineReferencesResponseCreateReference(Optional<ReferenceError> referenceErrorValue,
        Optional<Error> errorValue,
        Optional<UnknownArm> unknownValue)
    {
        _referenceErrorValue = referenceErrorValue;
        _errorValue = errorValue;
        _unknownValue = unknownValue;
    }

    public static V1EngineReferencesResponseCreateReference ReferenceError(ReferenceError value) =>
        new(Optional<ReferenceError>.Some(value), default, default);

    public static V1EngineReferencesResponseCreateReference Error(Error value) =>
        new(default, Optional<Error>.Some(value), default);

    internal static V1EngineReferencesResponseCreateReference Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetReferenceError([NotNullWhen(true)] out ReferenceError? value) =>
        _referenceErrorValue.TryGetValue(out value);

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V1EngineReferencesResponseCreateReference(ReferenceError value) =>
        ReferenceError(value);

    public static implicit operator V1EngineReferencesResponseCreateReference(Error value) => Error(value);

    public TResult Match<TResult>(Func<ReferenceError, TResult> onReferenceError,
        Func<Error, TResult> onError,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetReferenceError(out var referenceErrorValue) => onReferenceError(referenceErrorValue),
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException(
                $"{nameof(V1EngineReferencesResponseCreateReference)} holds no value.")
        };

    public void Match(Action<ReferenceError> onReferenceError, Action<Error> onError, Action<JsonElement> otherwise)
    {
        if (TryGetReferenceError(out var referenceErrorValue)) onReferenceError(referenceErrorValue);
        else if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException(
            $"{nameof(V1EngineReferencesResponseCreateReference)} holds no value.");
    }

    public virtual bool Equals(V1EngineReferencesResponseCreateReference? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetReferenceError(out var value) => other.TryGetReferenceError(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetError(out var value) => other.TryGetError(out var otherValue)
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

        if (TryGetReferenceError(out var referenceErrorValue))
        {
            hash.Add(0);
            hash.AddValue(referenceErrorValue);
        }
        else if (TryGetError(out var errorValue))
        {
            hash.Add(1);
            hash.AddValue(errorValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V1EngineReferencesResponseCreateReferenceConverter : JsonConverter<V1EngineReferencesResponseCreateReference>
{
    public override V1EngineReferencesResponseCreateReference Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ReferenceError>(root, options, out var referenceErrorValue))
        {
            return V1EngineReferencesResponseCreateReference.ReferenceError(referenceErrorValue);
        }
        if (JsonSerializer.TryDeserialize<Error>(root, options, out var errorValue))
        {
            return V1EngineReferencesResponseCreateReference.Error(errorValue);
        }
        return V1EngineReferencesResponseCreateReference.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer,
        V1EngineReferencesResponseCreateReference value,
        JsonSerializerOptions options)
    {
        if (value.TryGetReferenceError(out var referenceErrorValue))
        {
            JsonSerializer.Serialize(writer, referenceErrorValue, options);
        }
        else if (value.TryGetError(out var errorValue))
        {
            JsonSerializer.Serialize(writer, errorValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException(
                $"{nameof(V1EngineReferencesResponseCreateReference)} contains no valid value to serialize.");
        }
    }
}
