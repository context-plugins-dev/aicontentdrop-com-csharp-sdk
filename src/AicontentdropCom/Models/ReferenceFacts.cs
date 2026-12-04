using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

/// <summary>
/// What was seen in a reference, in words only: no frame, thumbnail or link to the media ever appears here. An answer always carries every list, empty when nothing of that kind was seen.
/// </summary>
public record ReferenceFacts
{
    /// <summary>
    /// The reference in a few sentences.
    /// </summary>
    [JsonPropertyName("summary")]
    [MaxLength(600)]
    public required string Summary
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One entry per shot, in order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shots")]
    [MaxLength(60)]
    public IReadOnlyList<ReferenceShot>? Shots { get; init; }

    /// <summary>
    /// The people and characters in it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cast")]
    [MaxLength(12)]
    public IReadOnlyList<Cast>? Cast { get; init; }

    /// <summary>
    /// The visual style.
    /// </summary>
    [JsonPropertyName("look")]
    public required Look Look
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Dialogue or on-screen words heard or read, in order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lines")]
    [MaxLength(40)]
    public IReadOnlyList<string>? Lines { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("durationSeconds")]
    [Minimum(0.0)]
    public double? DurationSeconds { get; init; }

    /// <summary>
    /// How many frames were read to write this.
    /// </summary>
    [JsonPropertyName("frameCount")]
    [Minimum(0)]
    public required int FrameCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReferenceFacts? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Summary.ValueEquals(other.Summary)
            && Shots.ValueEquals(other.Shots)
            && Cast.ValueEquals(other.Cast)
            && Look.ValueEquals(other.Look)
            && Lines.ValueEquals(other.Lines)
            && DurationSeconds.ValueEquals(other.DurationSeconds)
            && FrameCount.ValueEquals(other.FrameCount)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Summary);
        hash.AddValue(Shots);
        hash.AddValue(Cast);
        hash.AddValue(Look);
        hash.AddValue(Lines);
        hash.AddValue(DurationSeconds);
        hash.AddValue(FrameCount);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
