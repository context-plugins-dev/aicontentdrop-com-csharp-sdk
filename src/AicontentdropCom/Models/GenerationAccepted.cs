using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

/// <summary>
/// 202 from either generation endpoint. <c>video</c> carries the job for images too — one shape across both so a client needs one parser.
/// </summary>
public record GenerationAccepted
{
    /// <summary>
    /// true when X-Sandbox: true was sent. Nothing was generated and no credits were spent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sandbox")]
    public bool? Sandbox { get; init; }

    /// <summary>
    /// A submitted generation. Submit-and-poll: this is the acknowledgement, not the result. Poll GET /v1/videos/{id} until status is completed or failed.
    /// </summary>
    [JsonPropertyName("video")]
    public required GenerationJob Video
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
