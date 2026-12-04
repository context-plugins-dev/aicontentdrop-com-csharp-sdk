using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

/// <summary>
/// Agent Skills Discovery 0.2.0 index.
/// </summary>
public record AgentSkillsIndex
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("$schema")]
    [Format(FormatKind.Uri)]
    public string? Schema { get; init; }

    [JsonPropertyName("skills")]
    public required IReadOnlyList<AgentSkill> Skills
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentSkillsIndex? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Schema.ValueEquals(other.Schema)
            && Skills.ValueEquals(other.Skills)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Schema);
        hash.AddValue(Skills);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
