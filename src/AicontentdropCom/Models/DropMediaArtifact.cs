using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

/// <summary>
/// One rendered video, image or ad. <c>model_label</c> is the product name, never an internal id. <c>review</c> appears once the piece has been reviewed; <c>actions</c> appears only on GET /v1/engine/runs/{id}, and only when there is something to offer.
/// </summary>
public record DropMediaArtifact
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

    /// <summary>
    /// Where the piece is: <c>queued</c>, <c>generating</c> or <c>running</c>, <c>done</c> or <c>succeeded</c>, or <c>failed</c>. <c>media.status</c> says whether it can be shown.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Present only once <c>media.status</c> is <c>ready</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public string? Url { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thumbnail")]
    [Format(FormatKind.Uri)]
    public string? Thumbnail { get; init; }

    /// <summary>
    /// Whether a piece of media is ready to show. <c>url</c> is present only while <c>status</c> is <c>ready</c>.
    /// </summary>
    [JsonPropertyName("media")]
    public required DropMedia Media
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("model_label")]
    public string? ModelLabel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credits_used")]
    public double? CreditsUsed { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duration_seconds")]
    public double? DurationSeconds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    /// <summary>
    /// How a finished piece was reviewed, in words: a 0-100 score, a verdict, the reasons and the notes. It appears where <c>features.judge</c> on GET /v1/engine/lanes is on, once the piece has been looked at. No model id appears here: <c>offer</c> names the alternative by its product label.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("review")]
    public DropPieceReview? Review { get; init; }

    /// <summary>
    /// What can be done to this piece now, for POST /v1/engine/runs/{id}/actions/{actionId}.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actions")]
    public IReadOnlyList<DropArtifactAction>? Actions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropMediaArtifact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Status.ValueEquals(other.Status)
            && Url.ValueEquals(other.Url)
            && Thumbnail.ValueEquals(other.Thumbnail)
            && Media.ValueEquals(other.Media)
            && ModelLabel.ValueEquals(other.ModelLabel)
            && CreditsUsed.ValueEquals(other.CreditsUsed)
            && DurationSeconds.ValueEquals(other.DurationSeconds)
            && Error.ValueEquals(other.Error)
            && Review.ValueEquals(other.Review)
            && Actions.ValueEquals(other.Actions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(CreatedAt);
        hash.AddValue(Status);
        hash.AddValue(Url);
        hash.AddValue(Thumbnail);
        hash.AddValue(Media);
        hash.AddValue(ModelLabel);
        hash.AddValue(CreditsUsed);
        hash.AddValue(DurationSeconds);
        hash.AddValue(Error);
        hash.AddValue(Review);
        hash.AddValue(Actions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
