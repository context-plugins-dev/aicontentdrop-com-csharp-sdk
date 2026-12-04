using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

/// <summary>
/// The drop and the step, after the decision was recorded.
/// </summary>
public record DropApproved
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
