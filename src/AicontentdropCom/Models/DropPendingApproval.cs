using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

/// <summary>
/// The decision a drop is waiting on. Pass <c>task_id</c> and <c>quote_id</c> back exactly as given to POST /v1/engine/runs/{id}/approve. The quote fixes the credit ceiling for that one step and lapses at <c>expires_at</c>; once it lapses the engine prices the step again by itself, and <c>quote_id</c> is null until the new price lands.
/// </summary>
public record DropPendingApproval
{
    [JsonPropertyName("task_id")]
    public required Guid TaskId { get; init; }

    /// <summary>
    /// The signed quote for that exact step. Null while a price that ran out is being refreshed: read the drop again in about a minute for the new one.
    /// </summary>
    [JsonPropertyName("quote_id")]
    public required string? QuoteId { get; init; }

    /// <summary>
    /// The credit ceiling this decision fixes; null while the price is being refreshed.
    /// </summary>
    [JsonPropertyName("credits")]
    public required double? Credits { get; init; }

    /// <summary>
    /// What the step makes, in plain words.
    /// </summary>
    [JsonPropertyName("what")]
    public required string What
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// When this price lapses.
    /// </summary>
    [JsonPropertyName("expires_at")]
    public required DateTimeOffset? ExpiresAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
