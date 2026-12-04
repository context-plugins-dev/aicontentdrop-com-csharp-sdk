using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// A refusal from the reference routes. <c>error</c> is the code to branch on and <c>message</c> the sentence a person reads. Every code except <c>reference_unreadable</c> is answered before anything is stored, and <c>vision_unavailable</c>, <c>analysis_cap</c>, <c>reference_busy</c> and <c>insufficient_scope</c> before any of the body is read.
/// </summary>
public record ReferenceErrorError
{
    [JsonPropertyName("error")]
    public required ErrorVisionUnavailable Error
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Only on <c>insufficient_scope</c>: the engine's own code for the same refusal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("code")]
    public CodeInsufficientscope? Code { get; init; }

    /// <summary>
    /// What went wrong, in plain words.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Only on <c>analysis_cap</c>: when this account's reference reads for the day start again.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reset_at")]
    public DateTimeOffset? ResetAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
