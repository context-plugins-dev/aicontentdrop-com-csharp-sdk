using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

public record V1EngineChatRequest
{
    /// <summary>
    /// The drop to continue. Omit to start a new one from this message.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("run_id")]
    public Guid? RunId { get; init; }

    /// <summary>
    /// What you want next, in words.
    /// </summary>
    [JsonPropertyName("message")]
    [StringLength(8000, MinimumLength = 1)]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How much effort to spend planning the turn. Depth only — it changes no capability.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thinking_mode")]
    public ThinkingMode? ThinkingMode { get; init; }

    /// <summary>
    /// Sets the mode when this call starts a new drop; ignored on an existing one. <c>confirm_each</c>, the mode this document describes, stops for a decision before every step that charges credits; omit it to get it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("approval_mode")]
    public ApprovalModeV1EngineChatRequest? ApprovalMode { get; init; }

    /// <summary>
    /// Sets the credit ceiling when this call starts a new drop. A step that would pass it stops, and approving cannot lift it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("budget_credits")]
    [Minimum(0)]
    [Maximum(100000)]
    public int? BudgetCredits { get; init; }

    /// <summary>
    /// Public https URLs of images or clips to work from, at most 8.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attachments")]
    [MaxLength(8)]
    public IReadOnlyList<string>? Attachments { get; init; }

    /// <summary>
    /// What is being made, for what, how long, on which recipe. Every field is optional: a brief is filled in as it is settled. <c>reference_class</c> and <c>reference_facts</c> are settings, not questions: send the <c>facts</c> POST /v1/engine/analyze answered to skip the drop's own reading step, which otherwise copies that reading, or waits for it while a long clip is still being read; send a class to choose it yourself.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brief")]
    public DropBrief? Brief { get; init; }

    /// <summary>
    /// Recorded when the drop is created and never read from the wire again.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mode")]
    public Mode? Mode { get; init; }

    /// <summary>
    /// Which surface opened the drop. Provenance only; nothing branches on it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public SourceV1EngineChatRequest? Source { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(V1EngineChatRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RunId.ValueEquals(other.RunId)
            && Message.ValueEquals(other.Message)
            && ThinkingMode.ValueEquals(other.ThinkingMode)
            && ApprovalMode.ValueEquals(other.ApprovalMode)
            && BudgetCredits.ValueEquals(other.BudgetCredits)
            && Attachments.ValueEquals(other.Attachments)
            && Brief.ValueEquals(other.Brief)
            && Mode.ValueEquals(other.Mode)
            && Source.ValueEquals(other.Source)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RunId);
        hash.AddValue(Message);
        hash.AddValue(ThinkingMode);
        hash.AddValue(ApprovalMode);
        hash.AddValue(BudgetCredits);
        hash.AddValue(Attachments);
        hash.AddValue(Brief);
        hash.AddValue(Mode);
        hash.AddValue(Source);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
