using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

/// <summary>
/// One of the Director's notes: which direction the drop planned with, and why, in words.
/// </summary>
public record DropDirectorNote
{
    [JsonPropertyName("skill")]
    [MaxLength(80)]
    public required string Skill
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("why")]
    [MaxLength(300)]
    public required string Why
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
