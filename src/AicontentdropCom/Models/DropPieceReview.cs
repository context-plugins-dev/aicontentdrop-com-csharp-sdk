using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// How a finished piece was reviewed, in words: a 0-100 score, a verdict, the reasons and the notes. It appears where <c>features.judge</c> on GET /v1/engine/lanes is on, once the piece has been looked at. No model id appears here: <c>offer</c> names the alternative by its product label.
/// </summary>
public record DropPieceReview
{
    [JsonPropertyName("score")]
    [Minimum(0)]
    [Maximum(100)]
    public required int Score { get; init; }

    /// <summary>
    /// <c>accept</c>: the piece stands. <c>retry</c>: a retry with one change to the prompt was proposed. <c>switch</c>: a retry on another model was proposed. <c>accepted_with_notes</c>: a retry was wanted but not proposed, so the piece stands and <c>offer</c> says what else to try. <c>unscored</c>: the piece was not reviewed this time.
    /// </summary>
    [JsonPropertyName("verdict")]
    public required Verdict Verdict
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("reasons")]
    [MaxLength(6)]
    public required IReadOnlyList<string> Reasons
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Each row scored 0 (fails), 1 (partly) or 2 (holds).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rubric")]
    public Rubric? Rubric { get; init; }

    /// <summary>
    /// Director's notes for this piece.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notes")]
    [MaxLength(12)]
    public IReadOnlyList<string>? Notes { get; init; }

    /// <summary>
    /// Only on a piece that is itself a retry: the step it made again.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retry_of")]
    public string? RetryOf { get; init; }

    /// <summary>
    /// The retry step this review proposed, when it proposed one. It is an ordinary step in the drop's <c>tasks</c>: it waits for POST /v1/engine/runs/{id}/approve with its own quote, and nothing is charged unless it succeeds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retry_task_id")]
    public string? RetryTaskId { get; init; }

    /// <summary>
    /// Another model to try, named by its product label. When <c>retry_task_id</c> is set, approving that step is taking the offer; otherwise the piece's <c>actions</c> list carries the matching action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("offer")]
    public Offer? Offer { get; init; }

    [JsonPropertyName("judged_at")]
    public required DateTimeOffset JudgedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropPieceReview? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Score.ValueEquals(other.Score)
            && Verdict.ValueEquals(other.Verdict)
            && Reasons.ValueEquals(other.Reasons)
            && Rubric.ValueEquals(other.Rubric)
            && Notes.ValueEquals(other.Notes)
            && RetryOf.ValueEquals(other.RetryOf)
            && RetryTaskId.ValueEquals(other.RetryTaskId)
            && Offer.ValueEquals(other.Offer)
            && JudgedAt.ValueEquals(other.JudgedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Score);
        hash.AddValue(Verdict);
        hash.AddValue(Reasons);
        hash.AddValue(Rubric);
        hash.AddValue(Notes);
        hash.AddValue(RetryOf);
        hash.AddValue(RetryTaskId);
        hash.AddValue(Offer);
        hash.AddValue(JudgedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
