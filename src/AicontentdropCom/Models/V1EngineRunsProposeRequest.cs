using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

public record V1EngineRunsProposeRequest
{
    /// <summary>
    /// The page to read.
    /// </summary>
    [JsonPropertyName("url")]
    [StringLength(2048, MinimumLength = 4)]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
