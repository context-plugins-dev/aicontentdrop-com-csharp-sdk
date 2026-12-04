using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

public record V1ModelsCostResponseEstimateCostBatch
{
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    /// <summary>
    /// Sum across every item that resolved
    /// </summary>
    [JsonPropertyName("credits_total")]
    public required double CreditsTotal { get; init; }

    [JsonPropertyName("items")]
    public required IReadOnlyList<ItemV1ModelsCostResponse> Items
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1ModelsCostResponseEstimateCostBatch? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Count.ValueEquals(other.Count)
            && CreditsTotal.ValueEquals(other.CreditsTotal)
            && Items.ValueEquals(other.Items)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Count);
        hash.AddValue(CreditsTotal);
        hash.AddValue(Items);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
