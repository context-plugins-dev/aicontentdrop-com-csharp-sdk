using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

/// <summary>
/// Every recipe a drop can follow, whether this account may start drops, and which optional parts are on for it. Reading it grants nothing: every write checks again.
/// </summary>
public record DropLanes
{
    [JsonPropertyName("lanes")]
    public required IReadOnlyList<DropLane> Lanes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("access")]
    public required Access Access
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("features")]
    public required Features Features
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropLanes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Lanes.ValueEquals(other.Lanes)
            && Access.ValueEquals(other.Access)
            && Features.ValueEquals(other.Features)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Lanes);
        hash.AddValue(Access);
        hash.AddValue(Features);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
