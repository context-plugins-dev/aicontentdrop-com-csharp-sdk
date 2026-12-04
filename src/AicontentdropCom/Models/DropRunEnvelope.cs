using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

/// <summary>
/// The drop after the write that was asked for.
/// </summary>
public record DropRunEnvelope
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
