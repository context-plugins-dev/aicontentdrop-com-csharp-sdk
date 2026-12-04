using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

/// <summary>
/// Each row scored 0 (fails), 1 (partly) or 2 (holds).
/// </summary>
public record Rubric
{
    /// <summary>
    /// The cast looks as planned, and the same from frame to frame.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("identity")]
    [Minimum(0)]
    [Maximum(2)]
    public int? Identity { get; init; }

    /// <summary>
    /// The visual style and palette hold.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("look")]
    [Minimum(0)]
    [Maximum(2)]
    public int? Look { get; init; }

    /// <summary>
    /// The planned action can be read.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readableAction")]
    [Minimum(0)]
    [Maximum(2)]
    public int? ReadableAction { get; init; }

    /// <summary>
    /// No warping, flicker or melted detail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stability")]
    [Minimum(0)]
    [Maximum(2)]
    public int? Stability { get; init; }

    /// <summary>
    /// Cuts and timing fall where the plan says.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cutsLand")]
    [Minimum(0)]
    [Maximum(2)]
    public int? CutsLand { get; init; }

    /// <summary>
    /// How much of the running time is usable as it is.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usableSeconds")]
    [Minimum(0)]
    [Maximum(2)]
    public int? UsableSeconds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
