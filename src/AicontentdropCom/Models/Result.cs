using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

public record Result
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// HTTP status this operation would have returned on its own.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public int? Status { get; init; }

    /// <summary>
    /// The operation result, or null when it failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("body")]
    public IReadOnlyDictionary<string, JsonElement>? Body
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public ErrorResult? Error { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Result? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Status.ValueEquals(other.Status)
            && Body.ValueEquals(other.Body)
            && Error.ValueEquals(other.Error)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Status);
        hash.AddValue(Body);
        hash.AddValue(Error);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
