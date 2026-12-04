using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

public record V1EngineRunsRequestUpdateDrop
{
    /// <summary>
    /// The revision this write expects. A stale one is answered 409 REVISION_CONFLICT.
    /// </summary>
    [JsonPropertyName("revision")]
    [Minimum(0)]
    public required int Revision { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    [StringLength(200, MinimumLength = 1)]
    public string? Title { get; init; }

    /// <summary>
    /// <c>confirm_each</c>, the mode this document describes: the drop stops for a decision before every step that charges credits.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approval_mode")]
    public ApprovalModeV1EngineRunsRequestUpdateDrop? ApprovalMode { get; init; }

    /// <summary>
    /// Null removes the ceiling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("budget_credits")]
    [Minimum(0)]
    [Maximum(100000)]
    public int? BudgetCredits { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
