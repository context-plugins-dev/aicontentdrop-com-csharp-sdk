using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

/// <summary>
/// What a page read learned about the product.
/// </summary>
public record Brand
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value_props")]
    public IReadOnlyList<string>? ValueProps { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cta")]
    public string? Cta { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tone")]
    public string? Tone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("product_images")]
    [Minimum(0)]
    public int? ProductImages { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Brand? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ValueProps.ValueEquals(other.ValueProps)
            && Cta.ValueEquals(other.Cta)
            && Tone.ValueEquals(other.Tone)
            && ProductImages.ValueEquals(other.ProductImages)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ValueProps);
        hash.AddValue(Cta);
        hash.AddValue(Tone);
        hash.AddValue(ProductImages);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
