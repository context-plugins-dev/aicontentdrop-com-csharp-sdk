using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

public record V1EngineRunsActionsRequest
{
    /// <summary>
    /// The id of the artifact the action is for.
    /// </summary>
    [JsonPropertyName("artifact_id")]
    [StringLength(200, MinimumLength = 1)]
    public required string ArtifactId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Which kind of artifact it is. Optional; it settles which one is meant when two kinds share an id.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bucket")]
    public BucketV1EngineRunsActionsRequest? Bucket { get; init; }

    /// <summary>
    /// Optional. When given it must be the drop's current revision; without it a busy drop is read again and the action retried.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    [Minimum(0)]
    public int? Revision { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
