using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models.AnyOf;

/// <summary>
/// Only on an episode step (<c>produce.drama</c>) or a recreation step (<c>analyze.reference</c>, <c>plan.shotlist</c>, <c>produce.recreate</c>): which project or recreation it works on, and whether the step adopted one it found. No other step carries an output.
/// </summary>
[JsonConverter(typeof(OutputDropTaskOneOfConverter))]
public record OutputDropTaskOneOf
{
    private readonly Optional<Output> _outputValue;

    private readonly Optional<OutputDropTask> _outputDropTaskValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private OutputDropTaskOneOf(Optional<Output> outputValue,
        Optional<OutputDropTask> outputDropTaskValue,
        Optional<UnknownArm> unknownValue)
    {
        _outputValue = outputValue;
        _outputDropTaskValue = outputDropTaskValue;
        _unknownValue = unknownValue;
    }

    public static OutputDropTaskOneOf Output(Output value) => new(Optional<Output>.Some(value), default, default);

    public static OutputDropTaskOneOf OutputDropTask(OutputDropTask value) =>
        new(default, Optional<OutputDropTask>.Some(value), default);

    internal static OutputDropTaskOneOf Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetOutput([NotNullWhen(true)] out Output? value) => _outputValue.TryGetValue(out value);

    public bool TryGetOutputDropTask([NotNullWhen(true)] out OutputDropTask? value) =>
        _outputDropTaskValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator OutputDropTaskOneOf(Output value) => Output(value);

    public static implicit operator OutputDropTaskOneOf(OutputDropTask value) => OutputDropTask(value);

    public TResult Match<TResult>(Func<Output, TResult> onOutput,
        Func<OutputDropTask, TResult> onOutputDropTask,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetOutput(out var outputValue) => onOutput(outputValue),
            _ when TryGetOutputDropTask(out var outputDropTaskValue) => onOutputDropTask(outputDropTaskValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(OutputDropTaskOneOf)} holds no value.")
        };

    public void Match(Action<Output> onOutput, Action<OutputDropTask> onOutputDropTask, Action<JsonElement> otherwise)
    {
        if (TryGetOutput(out var outputValue)) onOutput(outputValue);
        else if (TryGetOutputDropTask(out var outputDropTaskValue)) onOutputDropTask(outputDropTaskValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(OutputDropTaskOneOf)} holds no value.");
    }

    public virtual bool Equals(OutputDropTaskOneOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetOutput(out var value) => other.TryGetOutput(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetOutputDropTask(out var value) => other.TryGetOutputDropTask(out var otherValue)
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

        if (TryGetOutput(out var outputValue))
        {
            hash.Add(0);
            hash.AddValue(outputValue);
        }
        else if (TryGetOutputDropTask(out var outputDropTaskValue))
        {
            hash.Add(1);
            hash.AddValue(outputDropTaskValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class OutputDropTaskOneOfConverter : JsonConverter<OutputDropTaskOneOf>
{
    public override OutputDropTaskOneOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Output>(root, options, out var outputValue))
        {
            return OutputDropTaskOneOf.Output(outputValue);
        }
        if (JsonSerializer.TryDeserialize<OutputDropTask>(root, options, out var outputDropTaskValue))
        {
            return OutputDropTaskOneOf.OutputDropTask(outputDropTaskValue);
        }
        return OutputDropTaskOneOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, OutputDropTaskOneOf value, JsonSerializerOptions options)
    {
        if (value.TryGetOutput(out var outputValue))
        {
            JsonSerializer.Serialize(writer, outputValue, options);
        }
        else if (value.TryGetOutputDropTask(out var outputDropTaskValue))
        {
            JsonSerializer.Serialize(writer, outputDropTaskValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(OutputDropTaskOneOf)} contains no valid value to serialize.");
        }
    }
}
