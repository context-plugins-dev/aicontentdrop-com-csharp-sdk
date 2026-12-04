using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

/// <summary>
/// The drop, the step the action added, and the action as it was offered.
/// </summary>
public record DropActionTaken
{
    /// <summary>
    /// One drop, as every caller sees it. <c>phase</c> is a property of the drop, never a place to navigate to; <c>revision</c> is bumped by every write and is what a conditional write is checked against.
    /// </summary>
    [JsonPropertyName("run")]
    public required DropRun Run
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One step of a drop. A step that can charge credits is parked in <c>waiting_approval</c> with <c>quoteId</c> set until it is answered; the inputs and outputs a producer saw are not part of this projection.
    /// </summary>
    [JsonPropertyName("task")]
    public required DropTask Task
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One thing that can be done to an artifact, offered by the drop as it stands now. Send it with POST /v1/engine/runs/{id}/actions/{actionId}. None charges by itself: a step that costs credits is priced first and waits for approval like every other step.
    /// </summary>
    [JsonPropertyName("action")]
    public required DropArtifactAction Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
