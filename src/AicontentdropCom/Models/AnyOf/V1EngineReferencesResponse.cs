using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models.AnyOf;

[JsonConverter(typeof(V1EngineReferencesResponseConverter))]
public record V1EngineReferencesResponse
{
    private readonly Optional<ReferenceError> _referenceErrorValue;

    private readonly Optional<DropError> _dropErrorValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V1EngineReferencesResponse(Optional<ReferenceError> referenceErrorValue,
        Optional<DropError> dropErrorValue,
        Optional<UnknownArm> unknownValue)
    {
        _referenceErrorValue = referenceErrorValue;
        _dropErrorValue = dropErrorValue;
        _unknownValue = unknownValue;
    }

    public static V1EngineReferencesResponse ReferenceError(ReferenceError value) =>
        new(Optional<ReferenceError>.Some(value), default, default);

    public static V1EngineReferencesResponse DropError(DropError value) =>
        new(default, Optional<DropError>.Some(value), default);

    internal static V1EngineReferencesResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetReferenceError([NotNullWhen(true)] out ReferenceError? value) =>
        _referenceErrorValue.TryGetValue(out value);

    public bool TryGetDropError([NotNullWhen(true)] out DropError? value) => _dropErrorValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V1EngineReferencesResponse(ReferenceError value) => ReferenceError(value);

    public static implicit operator V1EngineReferencesResponse(DropError value) => DropError(value);

    public TResult Match<TResult>(Func<ReferenceError, TResult> onReferenceError,
        Func<DropError, TResult> onDropError,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetReferenceError(out var referenceErrorValue) => onReferenceError(referenceErrorValue),
            _ when TryGetDropError(out var dropErrorValue) => onDropError(dropErrorValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V1EngineReferencesResponse)} holds no value.")
        };

    public void Match(Action<ReferenceError> onReferenceError,
        Action<DropError> onDropError,
        Action<JsonElement> otherwise)
    {
        if (TryGetReferenceError(out var referenceErrorValue)) onReferenceError(referenceErrorValue);
        else if (TryGetDropError(out var dropErrorValue)) onDropError(dropErrorValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V1EngineReferencesResponse)} holds no value.");
    }

    public virtual bool Equals(V1EngineReferencesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetReferenceError(out var value) => other.TryGetReferenceError(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetDropError(out var value) => other.TryGetDropError(out var otherValue)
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
        else if (TryGetDropError(out var dropErrorValue))
        {
            hash.Add(1);
            hash.AddValue(dropErrorValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class V1EngineReferencesResponseConverter : JsonConverter<V1EngineReferencesResponse>
{
    public override V1EngineReferencesResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<ReferenceError>(root, options, out var referenceErrorValue))
        {
            return V1EngineReferencesResponse.ReferenceError(referenceErrorValue);
        }
        if (JsonSerializer.TryDeserialize<DropError>(root, options, out var dropErrorValue))
        {
            return V1EngineReferencesResponse.DropError(dropErrorValue);
        }
        return V1EngineReferencesResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, V1EngineReferencesResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetReferenceError(out var referenceErrorValue))
        {
            JsonSerializer.Serialize(writer, referenceErrorValue, options);
        }
        else if (value.TryGetDropError(out var dropErrorValue))
        {
            JsonSerializer.Serialize(writer, dropErrorValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(V1EngineReferencesResponse)} contains no valid value to serialize.");
        }
    }
}
