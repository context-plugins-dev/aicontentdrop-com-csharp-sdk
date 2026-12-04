using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// One thing that can be done to an artifact, offered by the drop as it stands now. Send it with POST /v1/engine/runs/{id}/actions/{actionId}. None charges by itself: a step that costs credits is priced first and waits for approval like every other step.
/// </summary>
public record DropArtifactAction
{
    /// <summary>
    /// The <c>actionId</c> to send, e.g. <c>try-model-…</c> to make a finished piece again on another model.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What a person reads on the control.
    /// </summary>
    [JsonPropertyName("label")]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What it costs, in words, before it is priced.
    /// </summary>
    [JsonPropertyName("creditLabel")]
    public required string CreditLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>queue</c> adds a step, <c>edit_brief</c> changes the brief and lays the board out again, <c>requeue</c> makes an existing piece again.
    /// </summary>
    [JsonPropertyName("behavior")]
    public required Behavior Behavior
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
