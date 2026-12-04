using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// A priced step, signed by this server. <c>credits</c> is the ceiling; nothing is charged unless the step succeeds.
/// </summary>
public record DropQuote
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonPropertyName("credits")]
    public required double Credits { get; init; }

    /// <summary>
    /// When the price lapses. On a kept price (<c>kept</c>), when it stops being kept.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public required DateTimeOffset ExpiresAt { get; init; }

    /// <summary>
    /// What this quote buys, in words.
    /// </summary>
    [JsonPropertyName("for")]
    public required string For
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approved")]
    public bool? Approved { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approved_at")]
    public DateTimeOffset? ApprovedAt { get; init; }

    /// <summary>
    /// Present only when the drop's own credit limit approved this price, not a person.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approved_by")]
    public ApprovedBy? ApprovedBy { get; init; }

    /// <summary>
    /// The credit limit that approved it, beside <c>approved_by</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approved_limit")]
    public double? ApprovedLimit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("declined")]
    public bool? Declined { get; init; }

    /// <summary>
    /// A refusal approving cannot lift: <c>over_budget</c> (the step would pass the drop's credit limit; raise it with PATCH budget_credits) or <c>no_limit</c> (the drop goes ahead on its own with no limit set).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("refusal")]
    public Refusal? Refusal { get; init; }

    /// <summary>
    /// Only on GET /v1/engine/runs/{id}: a step that made a try on this price keeps it, so it stays answerable until <c>expires_at</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kept")]
    public bool? Kept { get; init; }

    /// <summary>
    /// Only on GET /v1/engine/runs/{id}: a kept price whose life is over; its step will not run again.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kept_lapsed")]
    public bool? KeptLapsed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
