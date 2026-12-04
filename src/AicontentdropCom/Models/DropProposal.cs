using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

/// <summary>
/// Fields read from a pasted page, for a person to edit and then start a drop from. <c>brief</c> carries only the fields that cleared their threshold; <c>confidence</c> carries a number for every field that was judged, including the ones that did not clear.
/// </summary>
public record DropProposal
{
    [JsonPropertyName("proposal")]
    public required Proposal Proposal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
