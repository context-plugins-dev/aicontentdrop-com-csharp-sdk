using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

public record V1GenerateImageRequest
{
    [JsonPropertyName("prompt")]
    public required string Prompt
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Image model ID from /v1/models?type=image
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("model")]
    public string? Model { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("negativePrompt")]
    public string? NegativePrompt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageSize")]
    public string? ImageSize { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("width")]
    public int? Width { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("height")]
    public int? Height { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seed")]
    public int? Seed { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("steps")]
    public int? Steps { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputFormat")]
    public string? OutputFormat { get; init; }

    /// <summary>
    /// Source image for image-to-image models
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageUrl")]
    [Format(FormatKind.Uri)]
    public string? ImageUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("imageUrls")]
    public IReadOnlyList<string>? ImageUrls { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1GenerateImageRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Prompt.ValueEquals(other.Prompt)
            && Model.ValueEquals(other.Model)
            && NegativePrompt.ValueEquals(other.NegativePrompt)
            && ImageSize.ValueEquals(other.ImageSize)
            && Width.ValueEquals(other.Width)
            && Height.ValueEquals(other.Height)
            && Seed.ValueEquals(other.Seed)
            && Steps.ValueEquals(other.Steps)
            && OutputFormat.ValueEquals(other.OutputFormat)
            && ImageUrl.ValueEquals(other.ImageUrl)
            && ImageUrls.ValueEquals(other.ImageUrls)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Prompt);
        hash.AddValue(Model);
        hash.AddValue(NegativePrompt);
        hash.AddValue(ImageSize);
        hash.AddValue(Width);
        hash.AddValue(Height);
        hash.AddValue(Seed);
        hash.AddValue(Steps);
        hash.AddValue(OutputFormat);
        hash.AddValue(ImageUrl);
        hash.AddValue(ImageUrls);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
