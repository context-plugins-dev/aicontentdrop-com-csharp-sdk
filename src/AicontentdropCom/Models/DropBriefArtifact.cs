using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// The drop's settled brief, kept at <c>run.entities.brief.current</c>, with what was read for it.
/// </summary>
public record DropBriefArtifact
{
    [JsonPropertyName("id")]
    public string Id { get; } = "current";

    /// <summary>
    /// What is being made, for what, how long, on which recipe. Every field is optional: a brief is filled in as it is settled. <c>reference_class</c> and <c>reference_facts</c> are settings, not questions: send the <c>facts</c> POST /v1/engine/analyze answered to skip the drop's own reading step, which otherwise copies that reading, or waits for it while a long clip is still being read; send a class to choose it yourself.
    /// </summary>
    [JsonPropertyName("brief")]
    public required DropBrief Brief
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Where the fields came from.
    /// </summary>
    [JsonPropertyName("source")]
    public required Source Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Field name to a number between 0 and 1, for the fields that were judged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confidence")]
    public IReadOnlyDictionary<string, double>? Confidence
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The page the brief was read from, captured on this application's own storage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("screenshot_url")]
    [Format(FormatKind.Uri)]
    public string? ScreenshotUrl { get; init; }

    /// <summary>
    /// What a page read learned about the product.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brand")]
    public Brand? Brand { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("read_at")]
    public DateTimeOffset? ReadAt { get; init; }

    /// <summary>
    /// The Director's notes: which directions this drop planned with, and why.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("director_notes")]
    [MaxLength(12)]
    public IReadOnlyList<DropDirectorNote>? DirectorNotes { get; init; }

    /// <summary>
    /// What kind of material a reference is, as the reading judged it or as the caller set it: <c>cel_anime</c> (cel anime), <c>western_animation</c> (Western animation), <c>3d_animation</c> (3D animation), <c>live_action</c> (live action), <c>ugc</c> (a creator video), <c>product</c> (a product shot), <c>unknown</c> (not sure yet). It steers how a drop directs and reviews the work.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reference_class")]
    public ReferenceClass? ReferenceClass { get; init; }

    /// <summary>
    /// What was seen in a reference, in words only: no frame, thumbnail or link to the media ever appears here. An answer always carries every list, empty when nothing of that kind was seen.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reference_facts")]
    public ReferenceFacts? ReferenceFacts { get; init; }

    /// <summary>
    /// The reference this brief was made from: GET /v1/engine/references/{id} reads its words.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reference_id")]
    public string? ReferenceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_at")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropBriefArtifact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Brief.ValueEquals(other.Brief)
            && Source.ValueEquals(other.Source)
            && Confidence.ValueEquals(other.Confidence)
            && ScreenshotUrl.ValueEquals(other.ScreenshotUrl)
            && Brand.ValueEquals(other.Brand)
            && ReadAt.ValueEquals(other.ReadAt)
            && DirectorNotes.ValueEquals(other.DirectorNotes)
            && ReferenceClass.ValueEquals(other.ReferenceClass)
            && ReferenceFacts.ValueEquals(other.ReferenceFacts)
            && ReferenceId.ValueEquals(other.ReferenceId)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Brief);
        hash.AddValue(Source);
        hash.AddValue(Confidence);
        hash.AddValue(ScreenshotUrl);
        hash.AddValue(Brand);
        hash.AddValue(ReadAt);
        hash.AddValue(DirectorNotes);
        hash.AddValue(ReferenceClass);
        hash.AddValue(ReferenceFacts);
        hash.AddValue(ReferenceId);
        hash.AddValue(CreatedAt);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
