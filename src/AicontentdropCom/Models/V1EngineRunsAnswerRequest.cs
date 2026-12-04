using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

public record V1EngineRunsAnswerRequest
{
    /// <summary>
    /// Optional. When given it must be the drop's current revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    [Minimum(0)]
    public int? Revision { get; init; }

    /// <summary>
    /// Question id to the answer, as plain strings.
    /// </summary>
    [JsonPropertyName("answers")]
    public required IReadOnlyDictionary<string, string> Answers
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1EngineRunsAnswerRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Revision.ValueEquals(other.Revision)
            && Answers.ValueEquals(other.Answers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Revision);
        hash.AddValue(Answers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
