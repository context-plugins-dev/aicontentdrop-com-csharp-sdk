using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

public record Cast
{
    /// <summary>
    /// A short handle for this person or character, the same in every shot.
    /// </summary>
    [JsonPropertyName("key")]
    [MaxLength(40)]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("role")]
    [MaxLength(120)]
    public required string Role
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How they look, in words.
    /// </summary>
    [JsonPropertyName("look")]
    [MaxLength(400)]
    public required string Look
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
