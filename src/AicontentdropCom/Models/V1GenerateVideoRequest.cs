using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

public record V1GenerateVideoRequest
{
    /// <summary>
    /// What to generate, in natural language
    /// </summary>
    [JsonPropertyName("prompt")]
    public required string Prompt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Model ID from /v1/models (e.g. kling_3_0). Omit to let the platform choose.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aiModel")]
    public string? AiModel { get; init; }

    /// <summary>
    /// Clip length in seconds (model-dependent caps apply)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duration")]
    public double? Duration { get; init; } = 5d;

    /// <summary>
    /// 16:9, 9:16, or 1:1
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aspectRatio")]
    public string? AspectRatio { get; init; } = "16:9";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("style")]
    public string? Style { get; init; } = "cinematic";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("negativePrompt")]
    public string? NegativePrompt { get; init; }

    /// <summary>
    /// Optional image-to-video conditioning; must be a public https:// URL
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageUrl")]
    [Format(FormatKind.Uri)]
    public string? ImageUrl { get; init; }

    /// <summary>
    /// Multi-image references for models that support them
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageRefs")]
    public IReadOnlyList<ImageRef>? ImageRefs { get; init; }

    /// <summary>
    /// Convenience for a last_frame reference
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endFrameUrl")]
    [Format(FormatKind.Uri)]
    public string? EndFrameUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quality")]
    public string? Quality { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolution")]
    public string? Resolution { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mode")]
    public string? Mode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1GenerateVideoRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Prompt.ValueEquals(other.Prompt)
            && AiModel.ValueEquals(other.AiModel)
            && Duration.ValueEquals(other.Duration)
            && AspectRatio.ValueEquals(other.AspectRatio)
            && Style.ValueEquals(other.Style)
            && NegativePrompt.ValueEquals(other.NegativePrompt)
            && ImageUrl.ValueEquals(other.ImageUrl)
            && ImageRefs.ValueEquals(other.ImageRefs)
            && EndFrameUrl.ValueEquals(other.EndFrameUrl)
            && Quality.ValueEquals(other.Quality)
            && Resolution.ValueEquals(other.Resolution)
            && Mode.ValueEquals(other.Mode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Prompt);
        hash.AddValue(AiModel);
        hash.AddValue(Duration);
        hash.AddValue(AspectRatio);
        hash.AddValue(Style);
        hash.AddValue(NegativePrompt);
        hash.AddValue(ImageUrl);
        hash.AddValue(ImageRefs);
        hash.AddValue(EndFrameUrl);
        hash.AddValue(Quality);
        hash.AddValue(Resolution);
        hash.AddValue(Mode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
