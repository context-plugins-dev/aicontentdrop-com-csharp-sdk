using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

/// <summary>
/// Another model to try, named by its product label. When <c>retry_task_id</c> is set, approving that step is taking the offer; otherwise the piece's <c>actions</c> list carries the matching action.
/// </summary>
public record Offer
{
    /// <summary>
    /// The words on the offer, e.g. "Try the other model".
    /// </summary>
    [JsonPropertyName("label")]
    [MaxLength(60)]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The other model's product name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("model_label")]
    public string? ModelLabel { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
