using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

public record DropDeleted
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    /// <summary>
    /// One drop, as every caller sees it. <c>phase</c> is a property of the drop, never a place to navigate to; <c>revision</c> is bumped by every write and is what a conditional write is checked against.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("run")]
    public DropRun? Run { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
