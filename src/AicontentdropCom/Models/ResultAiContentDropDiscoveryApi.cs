using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

public record ResultAiContentDropDiscoveryApi
{
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("site")]
    public required string Site
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Relevance, 0-100
    /// </summary>
    [JsonPropertyName("score")]
    public required double Score { get; init; }

    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Schema.org representation of the item
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schema_object")]
    public IReadOnlyDictionary<string, JsonElement>? SchemaObject
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResultAiContentDropDiscoveryApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Url.ValueEquals(other.Url)
            && Name.ValueEquals(other.Name)
            && Site.ValueEquals(other.Site)
            && Score.ValueEquals(other.Score)
            && Description.ValueEquals(other.Description)
            && SchemaObject.ValueEquals(other.SchemaObject)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Url);
        hash.AddValue(Name);
        hash.AddValue(Site);
        hash.AddValue(Score);
        hash.AddValue(Description);
        hash.AddValue(SchemaObject);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
