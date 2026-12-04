using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// The drop's own narration of one piece of work: <c>labels</c> is [present tense, past tense], <c>unit</c> and <c>count</c> say what was counted. Every capability narrates in this one shape.
/// </summary>
public record DropToolGroup
{
    [JsonPropertyName("group_key")]
    public required string GroupKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("labels")]
    [MinLength(2)]
    [MaxLength(2)]
    public required IReadOnlyList<string> Labels
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("unit")]
    public required string Unit
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required StatusDropToolGroup Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public double? Count { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("query")]
    public string? Query { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stage")]
    public string? Stage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("progress")]
    public double? Progress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tiles")]
    public IReadOnlyList<Tile>? Tiles { get; init; }

    /// <summary>
    /// While a research step reads its source pages live: the path of this site's own frames route for that view. Null once the reading is over.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("live")]
    public Live? Live { get; init; }

    /// <summary>
    /// The public source pages the step opened, https only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sources")]
    public IReadOnlyList<SourceDropToolGroup>? Sources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropToolGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GroupKey.ValueEquals(other.GroupKey)
            && Labels.ValueEquals(other.Labels)
            && Unit.ValueEquals(other.Unit)
            && Status.ValueEquals(other.Status)
            && Count.ValueEquals(other.Count)
            && Query.ValueEquals(other.Query)
            && Stage.ValueEquals(other.Stage)
            && Progress.ValueEquals(other.Progress)
            && Tiles.ValueEquals(other.Tiles)
            && Live.ValueEquals(other.Live)
            && Sources.ValueEquals(other.Sources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GroupKey);
        hash.AddValue(Labels);
        hash.AddValue(Unit);
        hash.AddValue(Status);
        hash.AddValue(Count);
        hash.AddValue(Query);
        hash.AddValue(Stage);
        hash.AddValue(Progress);
        hash.AddValue(Tiles);
        hash.AddValue(Live);
        hash.AddValue(Sources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
