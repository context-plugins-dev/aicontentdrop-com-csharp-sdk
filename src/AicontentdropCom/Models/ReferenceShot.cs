using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// One shot of a reference, in plain words.
/// </summary>
public record ReferenceShot
{
    [JsonPropertyName("index")]
    [Minimum(0)]
    public required int Index { get; init; }

    /// <summary>
    /// The shot size: close-up, medium, wide and so on.
    /// </summary>
    [JsonPropertyName("size")]
    [MaxLength(40)]
    public required string Size
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What the camera does: static, slow push-in, handheld follow and so on.
    /// </summary>
    [JsonPropertyName("camera")]
    [MaxLength(120)]
    public required string Camera
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What happens in the shot.
    /// </summary>
    [JsonPropertyName("action")]
    [MaxLength(400)]
    public required string Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The kinds of beat the shot carries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("beatTags")]
    [MaxLength(4)]
    public IReadOnlyList<BeatTag>? BeatTags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("durationSeconds")]
    [Minimum(0.0)]
    public double? DurationSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReferenceShot? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Index.ValueEquals(other.Index)
            && Size.ValueEquals(other.Size)
            && Camera.ValueEquals(other.Camera)
            && Action.ValueEquals(other.Action)
            && BeatTags.ValueEquals(other.BeatTags)
            && DurationSeconds.ValueEquals(other.DurationSeconds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Index);
        hash.AddValue(Size);
        hash.AddValue(Camera);
        hash.AddValue(Action);
        hash.AddValue(BeatTags);
        hash.AddValue(DurationSeconds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
