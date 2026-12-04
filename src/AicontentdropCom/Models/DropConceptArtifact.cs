using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

/// <summary>
/// One angle, bound to the research rows it rests on.
/// </summary>
public record DropConceptArtifact
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonPropertyName("angle")]
    public required string Angle
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hook")]
    public string? Hook { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rationale")]
    public string? Rationale { get; init; }

    /// <summary>
    /// Ids in <c>research</c> this concept rests on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evidence")]
    public IReadOnlyList<string>? Evidence { get; init; }

    /// <summary>
    /// Only on GET /v1/engine/runs/{id}: what can be done to this item now.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actions")]
    public IReadOnlyList<DropArtifactAction>? Actions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropConceptArtifact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Angle.ValueEquals(other.Angle)
            && Hook.ValueEquals(other.Hook)
            && Rationale.ValueEquals(other.Rationale)
            && Evidence.ValueEquals(other.Evidence)
            && Actions.ValueEquals(other.Actions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(CreatedAt);
        hash.AddValue(Angle);
        hash.AddValue(Hook);
        hash.AddValue(Rationale);
        hash.AddValue(Evidence);
        hash.AddValue(Actions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
