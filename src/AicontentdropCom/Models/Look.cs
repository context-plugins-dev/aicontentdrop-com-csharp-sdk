using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

/// <summary>
/// The visual style.
/// </summary>
public record Look
{
    /// <summary>
    /// The style in a phrase.
    /// </summary>
    [JsonPropertyName("register")]
    [MaxLength(300)]
    public required string Register
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("palette")]
    [MaxLength(12)]
    public IReadOnlyList<string>? Palette { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notes")]
    [MaxLength(400)]
    public string? Notes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Look? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Register.ValueEquals(other.Register)
            && Palette.ValueEquals(other.Palette)
            && Notes.ValueEquals(other.Notes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Register);
        hash.AddValue(Palette);
        hash.AddValue(Notes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
