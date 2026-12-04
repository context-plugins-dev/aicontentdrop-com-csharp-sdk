using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

public record V1EngineRunsInterjectRequest
{
    /// <summary>
    /// What to fold into the current step.
    /// </summary>
    [JsonPropertyName("text")]
    [StringLength(4000, MinimumLength = 1)]
    public required string Text
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
