using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// One settled turn: what the drop said, everything it has made, and the decision it is now waiting on, if any.
/// </summary>
public record DropTurn
{
    [JsonPropertyName("run_id")]
    public required Guid RunId { get; init; }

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
    /// What the drop said back. Empty when the turn outlived its window and was answered 202.
    /// </summary>
    [JsonPropertyName("answer")]
    public required string Answer
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Everything a drop has made, keyed by kind and then by id. An artifact enters once and is referenced afterwards, so ids stay stable for the life of the drop. Instructions sent to a producer, internal model ids and job references are not part of this projection and never appear.
    /// </summary>
    [JsonPropertyName("artifacts")]
    public required DropEntities Artifacts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The decision a drop is waiting on. Pass <c>task_id</c> and <c>quote_id</c> back exactly as given to POST /v1/engine/runs/{id}/approve. The quote fixes the credit ceiling for that one step and lapses at <c>expires_at</c>; once it lapses the engine prices the step again by itself, and <c>quote_id</c> is null until the new price lands.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pending_approval")]
    public DropPendingApproval? PendingApproval { get; init; }

    /// <summary>
    /// Present when the drop needs the brief settled before it plans.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("questions")]
    public IReadOnlyList<DropQuestion>? Questions { get; init; }

    /// <summary>
    /// What to do next, in plain words, so a caller never has to infer it from the status.
    /// </summary>
    [JsonPropertyName("next_step")]
    public required string NextStep
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropTurn? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RunId.ValueEquals(other.RunId)
            && Phase.ValueEquals(other.Phase)
            && Status.ValueEquals(other.Status)
            && Answer.ValueEquals(other.Answer)
            && Artifacts.ValueEquals(other.Artifacts)
            && PendingApproval.ValueEquals(other.PendingApproval)
            && Questions.ValueEquals(other.Questions)
            && NextStep.ValueEquals(other.NextStep)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RunId);
        hash.AddValue(Phase);
        hash.AddValue(Status);
        hash.AddValue(Answer);
        hash.AddValue(Artifacts);
        hash.AddValue(PendingApproval);
        hash.AddValue(Questions);
        hash.AddValue(NextStep);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
