using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

public record Operation
{
    /// <summary>
    /// Your label for this operation, echoed in the result. Defaults to the array index.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// Only GET is accepted.
    /// </summary>
    [JsonPropertyName("method")]
    public string Method { get; } = "GET";

    /// <summary>
    /// A read path: /v1/models or /v1/models/{id}/cost, with an optional query string.
    /// </summary>
    [JsonPropertyName("path")]
    public required string Path
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
