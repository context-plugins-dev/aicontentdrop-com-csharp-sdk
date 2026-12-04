using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

public record V1EngineRunsApproveRequest
{
    /// <summary>
    /// The step waiting on a decision.
    /// </summary>
    [JsonPropertyName("task_id")]
    public required Guid TaskId { get; init; }

    /// <summary>
    /// The priced quote for that exact step. Refused if it is not the one on the step or its price has lapsed.
    /// </summary>
    [JsonPropertyName("quote_id")]
    public required string QuoteId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("decision")]
    public Decision? Decision { get; init; } = Decision.Approve;

    /// <summary>
    /// Optional. When given it must be the drop's current revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    [Minimum(0)]
    public int? Revision { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
