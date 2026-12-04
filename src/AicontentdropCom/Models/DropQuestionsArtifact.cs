using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// The questions a drop is waiting on, at <c>current</c>. Answer them with POST /v1/engine/runs/{id}/answer, keyed by their ids.
/// </summary>
public record DropQuestionsArtifact
{
    [JsonPropertyName("id")]
    public string Id { get; } = "current";

    [JsonPropertyName("questions")]
    public required IReadOnlyList<DropQuestion> Questions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("asked_at")]
    public required DateTimeOffset AskedAt { get; init; }

    /// <summary>
    /// Present once they were answered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("answered_at")]
    public DateTimeOffset? AnsweredAt { get; init; }

    /// <summary>
    /// <c>intake</c> when the brief itself was unsettled; <c>turn</c> when a planning turn asked.
    /// </summary>
    [JsonPropertyName("source")]
    public required SourceDropQuestionsArtifact Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropQuestionsArtifact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Questions.ValueEquals(other.Questions)
            && AskedAt.ValueEquals(other.AskedAt)
            && AnsweredAt.ValueEquals(other.AnsweredAt)
            && Source.ValueEquals(other.Source)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Questions);
        hash.AddValue(AskedAt);
        hash.AddValue(AnsweredAt);
        hash.AddValue(Source);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
