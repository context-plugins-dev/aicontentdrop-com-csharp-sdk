using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// The engine's own refusal envelope, on every status it answers itself, 500 included. <c>code</c> is what an agent branches on; <c>error</c> is the sentence a person reads. Distinct from the <c>{"error":{"code","message"}}</c> envelope the rest of /v1 uses, which is also what an account that is not enabled for drops gets back.
/// </summary>
public record DropErrorError
{
    /// <summary>
    /// The machine-readable reason.
    /// </summary>
    [JsonPropertyName("code")]
    public required CodeBriefunsupported Code
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What went wrong, in plain words.
    /// </summary>
    [JsonPropertyName("error")]
    public required string Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Field-level issues, when the body failed validation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("details")]
    public IReadOnlyList<IReadOnlyDictionary<string, JsonElement>>? Details
    {
        get;
        init => field = value?.ToOrdinalDictionaries();
    }

    /// <summary>
    /// Why a brief cannot be served as asked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reasons")]
    public IReadOnlyList<string>? Reasons { get; init; }

    /// <summary>
    /// One drop, as every caller sees it. <c>phase</c> is a property of the drop, never a place to navigate to; <c>revision</c> is bumped by every write and is what a conditional write is checked against.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("run")]
    public DropRun? Run { get; init; }

    /// <summary>
    /// On <c>TURN_FAILED</c> and <c>ENGINE_UNAVAILABLE</c> from POST /v1/engine/chat: the drop the message went to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("run_id")]
    public Guid? RunId { get; init; }

    /// <summary>
    /// One step of a drop. A step that can charge credits is parked in <c>waiting_approval</c> with <c>quoteId</c> set until it is answered; the inputs and outputs a producer saw are not part of this projection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("task")]
    public DropTask? Task { get; init; }

    /// <summary>
    /// Only on <c>DAILY_LIMIT</c>: when this account's count for the day opens again.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reset_at")]
    public DateTimeOffset? ResetAt { get; init; }

    /// <summary>
    /// Only on <c>PLAN_REQUIRED</c>: the same sentence as <c>error</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// Only on <c>PLAN_REQUIRED</c>: the lowest plan that may start drops.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("required")]
    public Required? Required { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropErrorError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Code.ValueEquals(other.Code)
            && Error.ValueEquals(other.Error)
            && Details.ValueEquals(other.Details)
            && Reasons.ValueEquals(other.Reasons)
            && Run.ValueEquals(other.Run)
            && RunId.ValueEquals(other.RunId)
            && Task.ValueEquals(other.Task)
            && ResetAt.ValueEquals(other.ResetAt)
            && Message.ValueEquals(other.Message)
            && Required.ValueEquals(other.Required)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Code);
        hash.AddValue(Error);
        hash.AddValue(Details);
        hash.AddValue(Reasons);
        hash.AddValue(Run);
        hash.AddValue(RunId);
        hash.AddValue(Task);
        hash.AddValue(ResetAt);
        hash.AddValue(Message);
        hash.AddValue(Required);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
