using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

public record AskResponse
{
    [JsonPropertyName("_meta")]
    public required Meta Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("query")]
    public required string Query
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("results")]
    public required IReadOnlyList<ResultAiContentDropDiscoveryApi> Results
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capabilities")]
    public IReadOnlyDictionary<string, JsonElement>? Capabilities
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AskResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Meta.ValueEquals(other.Meta)
            && Query.ValueEquals(other.Query)
            && Results.ValueEquals(other.Results)
            && Capabilities.ValueEquals(other.Capabilities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Meta);
        hash.AddValue(Query);
        hash.AddValue(Results);
        hash.AddValue(Capabilities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
