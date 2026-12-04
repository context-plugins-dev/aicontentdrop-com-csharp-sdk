using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// One recipe a drop can follow, as this account may use it today.
/// </summary>
public record DropLane
{
    [JsonPropertyName("id")]
    public required Id Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The recipe's name as a person reads it.
    /// </summary>
    [JsonPropertyName("label")]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether this account may use it today.
    /// </summary>
    [JsonPropertyName("open")]
    public required bool Open { get; init; }

    /// <summary>
    /// Why not, when <c>open</c> is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// The running times it serves, in seconds.
    /// </summary>
    [JsonPropertyName("durations")]
    public required IReadOnlyList<int> Durations
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropLane? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Label.ValueEquals(other.Label)
            && Open.ValueEquals(other.Open)
            && Reason.ValueEquals(other.Reason)
            && Durations.ValueEquals(other.Durations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Label);
        hash.AddValue(Open);
        hash.AddValue(Reason);
        hash.AddValue(Durations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
