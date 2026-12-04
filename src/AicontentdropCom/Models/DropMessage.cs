using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// One line of the drop's transcript. <c>trace</c> carries the narration groups recorded against that line.
/// </summary>
public record DropMessage
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("runId")]
    public required Guid RunId { get; init; }

    [JsonPropertyName("role")]
    public required Role Role
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("content")]
    public required string Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trace")]
    public IReadOnlyList<DropToolGroup>? Trace { get; init; }

    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && RunId.ValueEquals(other.RunId)
            && Role.ValueEquals(other.Role)
            && Content.ValueEquals(other.Content)
            && Trace.ValueEquals(other.Trace)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(RunId);
        hash.AddValue(Role);
        hash.AddValue(Content);
        hash.AddValue(Trace);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
