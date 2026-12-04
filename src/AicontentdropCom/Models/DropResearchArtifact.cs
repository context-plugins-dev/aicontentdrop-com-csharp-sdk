using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// One research row: an ad the search returned, or (<c>kind: format</c>) one of the platform's proven ad formats ranked against the brief. <c>demo</c> and <c>analysed</c> travel with every row, so a sample is never shown as observed and a metadata pass is never shown as watched.
/// </summary>
public record DropResearchArtifact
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platform")]
    public string? Platform { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thumbnail")]
    [Format(FormatKind.Uri)]
    public string? Thumbnail { get; init; }

    /// <summary>
    /// True for a sample row from a source that had no live data. Never presented as observed.
    /// </summary>
    [JsonPropertyName("demo")]
    public required bool Demo { get; init; }

    /// <summary>
    /// True when this row carries a recorded analysis.
    /// </summary>
    [JsonPropertyName("analysed")]
    public required bool Analysed { get; init; }

    /// <summary>
    /// The breakdown this drop paid for, when it did.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("decoded")]
    public IReadOnlyDictionary<string, JsonElement>? Decoded
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Absent means an ad the search returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kind")]
    public KindDropResearchArtifact? Kind { get; init; }

    /// <summary>
    /// Only on a format row: how well it fits the brief.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fit")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public double? Fit { get; init; }

    /// <summary>
    /// Why the row ranked where it did, in one line.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("whyMatched")]
    public string? WhyMatched { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public string? Group { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confidence")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public double? Confidence { get; init; }

    /// <summary>
    /// Only on GET /v1/engine/runs/{id}: what can be done to this item now.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actions")]
    public IReadOnlyList<DropArtifactAction>? Actions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropResearchArtifact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Platform.ValueEquals(other.Platform)
            && Title.ValueEquals(other.Title)
            && Thumbnail.ValueEquals(other.Thumbnail)
            && Demo.ValueEquals(other.Demo)
            && Analysed.ValueEquals(other.Analysed)
            && Decoded.ValueEquals(other.Decoded)
            && Kind.ValueEquals(other.Kind)
            && Fit.ValueEquals(other.Fit)
            && WhyMatched.ValueEquals(other.WhyMatched)
            && Group.ValueEquals(other.Group)
            && Confidence.ValueEquals(other.Confidence)
            && Actions.ValueEquals(other.Actions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(CreatedAt);
        hash.AddValue(Platform);
        hash.AddValue(Title);
        hash.AddValue(Thumbnail);
        hash.AddValue(Demo);
        hash.AddValue(Analysed);
        hash.AddValue(Decoded);
        hash.AddValue(Kind);
        hash.AddValue(Fit);
        hash.AddValue(WhyMatched);
        hash.AddValue(Group);
        hash.AddValue(Confidence);
        hash.AddValue(Actions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
