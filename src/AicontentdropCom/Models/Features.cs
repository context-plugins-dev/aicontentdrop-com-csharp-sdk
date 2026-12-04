using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

public record Features
{
    /// <summary>
    /// POST /v1/engine/analyze answers for this account. When false it is refused with 403 <c>vision_unavailable</c>.
    /// </summary>
    [JsonPropertyName("reference_intake")]
    public required bool ReferenceIntake { get; init; }

    /// <summary>
    /// Finished pieces of this account's drops are reviewed and carry <c>review</c>.
    /// </summary>
    [JsonPropertyName("judge")]
    public required bool Judge { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
