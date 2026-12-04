using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

public record AskRequest
{
    /// <summary>
    /// The question, in natural language
    /// </summary>
    [JsonPropertyName("query")]
    [MaxLength(500)]
    public required string Query
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
