using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

public record V1EngineRunsRequest
{
    /// <summary>
    /// What this drop is for, e.g. a launch week of short videos for a desk lamp.
    /// </summary>
    [JsonPropertyName("goal")]
    [StringLength(4000, MinimumLength = 1)]
    public required string Goal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Optional short name. Defaults to the first words of the goal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    [StringLength(200, MinimumLength = 1)]
    public string? Title { get; init; }

    /// <summary>
    /// <c>confirm_each</c>, the default and the mode this document describes: the drop stops for a decision before every step that charges credits. Omit it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approval_mode")]
    public ApprovalModeV1EngineRunsRequest? ApprovalMode { get; init; }

    /// <summary>
    /// Credit ceiling for this drop; a step that would pass it stops instead, and approving cannot lift it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("budget_credits")]
    [Minimum(0)]
    [Maximum(100000)]
    public int? BudgetCredits { get; init; }

    /// <summary>
    /// Optional: one of your boards for the drop to work on. What the drop lays out goes on that board. A board that is not yours, or does not exist, is refused with 404 CANVAS_NOT_FOUND before any drop is opened.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canvas_id")]
    [StringLength(200, MinimumLength = 1)]
    public string? CanvasId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
