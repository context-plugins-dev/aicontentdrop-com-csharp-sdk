using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models.AnyOf;

[JsonConverter(typeof(V1EngineRunsResponseConverter))]
public record V1EngineRunsResponse
{
    private readonly Optional<DropError> _dropErrorValue;

    private readonly Optional<Error> _errorValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private V1EngineRunsResponse(Optional<DropError> dropErrorValue,
        Optional<Error> errorValue,
        Optional<UnknownArm> unknownValue)
    {
        _dropErrorValue = dropErrorValue;
        _errorValue = errorValue;
        _unknownValue = unknownValue;
    }

    public static V1EngineRunsResponse DropError(DropError value) =>
        new(Optional<DropError>.Some(value), default, default);

    public static V1EngineRunsResponse Error(Error value) => new(default, Optional<Error>.Some(value), default);

    internal static V1EngineRunsResponse Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetDropError([NotNullWhen(true)] out DropError? value) => _dropErrorValue.TryGetValue(out value);

    public bool TryGetError([NotNullWhen(true)] out Error? value) => _errorValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator V1EngineRunsResponse(DropError value) => DropError(value);

    public static implicit operator V1EngineRunsResponse(Error value) => Error(value);

    public TResult Match<TResult>(Func<DropError, TResult> onDropError,
        Func<Error, TResult> onError,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDropError(out var dropErrorValue) => onDropError(dropErrorValue),
            _ when TryGetError(out var errorValue) => onError(errorValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(V1EngineRunsResponse)} holds no value.")
        };

    public void Match(Action<DropError> onDropError, Action<Error> onError, Action<JsonElement> otherwise)
    {
        if (TryGetDropError(out var dropErrorValue)) onDropError(dropErrorValue);
        else if (TryGetError(out var errorValue)) onError(errorValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(V1EngineRunsResponse)} holds no value.");
    }

    public virtual bool Equals(V1EngineRunsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetDropError(out var value) => other.TryGetDropError(out var otherValue)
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

        if (TryGetDropError(out var dropErrorValue))
        {
            hash.Add(0);
            hash.AddValue(dropErrorValue);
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

file sealed class V1EngineRunsResponseConverter : JsonConverter<V1EngineRunsResponse>
{
    public override V1EngineRunsResponse Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<DropError>(root, options, out var dropErrorValue))
        {
            return V1EngineRunsResponse.DropError(dropErrorValue);
        }
        if (JsonSerializer.TryDeserialize<Error>(root, options, out var errorValue))
        {
            return V1EngineRunsResponse.Error(errorValue);
        }
        return V1EngineRunsResponse.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, V1EngineRunsResponse value, JsonSerializerOptions options)
    {
        if (value.TryGetDropError(out var dropErrorValue))
        {
            JsonSerializer.Serialize(writer, dropErrorValue, options);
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
            throw new JsonException($"{nameof(V1EngineRunsResponse)} contains no valid value to serialize.");
        }
    }
}
