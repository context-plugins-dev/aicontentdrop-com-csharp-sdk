using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// One drop, as every caller sees it. <c>phase</c> is a property of the drop, never a place to navigate to; <c>revision</c> is bumped by every write and is what a conditional write is checked against.
/// </summary>
public record DropRun
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("title")]
    public required string Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("goal")]
    public required string Goal
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("phase")]
    public required Phase Phase
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public required Status Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Which recipe this drop follows. Null while the lane is still a question.
    /// </summary>
    [JsonPropertyName("lane")]
    public required LaneDropRun? Lane { get; init; }

    /// <summary>
    /// <c>confirm_each</c>: the drop stops for a decision before every step that would charge credits. <c>autonomous</c>: its owner set it to start priced steps that fit <c>budgetCredits</c> without asking each time.
    /// </summary>
    [JsonPropertyName("approvalMode")]
    public required ApprovalMode ApprovalMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The credit ceiling for the whole drop, or null for none. Approving a step cannot lift it.
    /// </summary>
    [JsonPropertyName("budgetCredits")]
    public required int? BudgetCredits { get; init; }

    [JsonPropertyName("creditsQuoted")]
    public required double CreditsQuoted { get; init; }

    /// <summary>
    /// Credits charged so far. Work that failed charges nothing.
    /// </summary>
    [JsonPropertyName("creditsSpent")]
    public required double CreditsSpent { get; init; }

    [JsonPropertyName("revision")]
    public required int Revision { get; init; }

    /// <summary>
    /// The board this drop builds its artifacts on, once it has one.
    /// </summary>
    [JsonPropertyName("canvasId")]
    public required string? CanvasId { get; init; }

    [JsonPropertyName("error")]
    public required string? Error { get; init; }

    /// <summary>
    /// Everything a drop has made, keyed by kind and then by id. An artifact enters once and is referenced afterwards, so ids stay stable for the life of the drop. Instructions sent to a producer, internal model ids and job references are not part of this projection and never appear.
    /// </summary>
    [JsonPropertyName("entities")]
    public required DropEntities Entities
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("counters")]
    public required IReadOnlyList<DropCounter> Counters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether this drop currently has a share link. The address itself is returned only to the POST that minted it.
    /// </summary>
    [JsonPropertyName("shared")]
    public required bool Shared { get; init; }

    /// <summary>
    /// A message's turn is still being planned or committed on this drop. <c>status</c> says what the drop was before that turn; while this is true, wait and read again instead of sending the message again.
    /// </summary>
    [JsonPropertyName("turnInProgress")]
    public required bool TurnInProgress { get; init; }

    /// <summary>
    /// Only on GET /v1/engine/runs/{id}: credits approved for steps that made a try with nothing to show for it. Whether that try was charged cannot be known yet, so they stay counted against the drop's credit limit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creditsInDoubt")]
    public double? CreditsInDoubt { get; init; }

    [JsonPropertyName("createdAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonPropertyName("updatedAt")]
    public required DateTimeOffset UpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropRun? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Title.ValueEquals(other.Title)
            && Goal.ValueEquals(other.Goal)
            && Phase.ValueEquals(other.Phase)
            && Status.ValueEquals(other.Status)
            && Lane.ValueEquals(other.Lane)
            && ApprovalMode.ValueEquals(other.ApprovalMode)
            && BudgetCredits.ValueEquals(other.BudgetCredits)
            && CreditsQuoted.ValueEquals(other.CreditsQuoted)
            && CreditsSpent.ValueEquals(other.CreditsSpent)
            && Revision.ValueEquals(other.Revision)
            && CanvasId.ValueEquals(other.CanvasId)
            && Error.ValueEquals(other.Error)
            && Entities.ValueEquals(other.Entities)
            && Counters.ValueEquals(other.Counters)
            && Shared.ValueEquals(other.Shared)
            && TurnInProgress.ValueEquals(other.TurnInProgress)
            && CreditsInDoubt.ValueEquals(other.CreditsInDoubt)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Title);
        hash.AddValue(Goal);
        hash.AddValue(Phase);
        hash.AddValue(Status);
        hash.AddValue(Lane);
        hash.AddValue(ApprovalMode);
        hash.AddValue(BudgetCredits);
        hash.AddValue(CreditsQuoted);
        hash.AddValue(CreditsSpent);
        hash.AddValue(Revision);
        hash.AddValue(CanvasId);
        hash.AddValue(Error);
        hash.AddValue(Entities);
        hash.AddValue(Counters);
        hash.AddValue(Shared);
        hash.AddValue(TurnInProgress);
        hash.AddValue(CreditsInDoubt);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
