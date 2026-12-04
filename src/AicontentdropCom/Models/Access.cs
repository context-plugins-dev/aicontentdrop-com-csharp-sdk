using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

public record Access
{
    /// <summary>
    /// Whether this account may start drops.
    /// </summary>
    [JsonPropertyName("allowed")]
    public required bool Allowed { get; init; }

    /// <summary>
    /// Why not, in one sentence. Present only when <c>allowed</c> is false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// The lowest plan that may start drops.
    /// </summary>
    [JsonPropertyName("required")]
    public string Required { get; } = "professional";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
