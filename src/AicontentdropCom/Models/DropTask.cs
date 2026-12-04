using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models.AnyOf;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// One step of a drop. A step that can charge credits is parked in <c>waiting_approval</c> with <c>quoteId</c> set until it is answered; the inputs and outputs a producer saw are not part of this projection.
/// </summary>
public record DropTask
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("runId")]
    public required Guid RunId { get; init; }

    [JsonPropertyName("kind")]
    public required KindDropTask Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("phase")]
    public required Phase Phase
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required StatusDropTask Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("quoteId")]
    public required string? QuoteId { get; init; }

    [JsonPropertyName("creditsUsed")]
    public required double CreditsUsed { get; init; }

    [JsonPropertyName("error")]
    public required string? Error { get; init; }

    /// <summary>
    /// Whether the step began: it started running, or a job exists for it. A submitted render can read <c>queued</c> between checks; this stays true.
    /// </summary>
    [JsonPropertyName("started")]
    public required bool Started { get; init; }

    /// <summary>
    /// Parked until its owner comes back with a credential that may spend. A key without the <c>generations:create</c> scope cannot move it; read the drop with one that can, or from the website.
    /// </summary>
    [JsonPropertyName("waitingForCredential")]
    public required bool WaitingForCredential { get; init; }

    /// <summary>
    /// Only on a retry a review proposed: the id of the step whose piece it makes again. It waits for approval with its own quote like any other step.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retry_of")]
    public string? RetryOf { get; init; }

    /// <summary>
    /// Only on an episode step (<c>produce.drama</c>) or a recreation step (<c>analyze.reference</c>, <c>plan.shotlist</c>, <c>produce.recreate</c>): which project or recreation it works on, and whether the step adopted one it found. No other step carries an output.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("output")]
    public OutputDropTaskOneOf? Output { get; init; }

    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
