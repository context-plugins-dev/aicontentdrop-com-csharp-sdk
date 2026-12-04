using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

public record Proposal
{
    [JsonPropertyName("source")]
    public string Source { get; } = "url";

    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// Field name to a number between 0 and 1.
    /// </summary>
    [JsonPropertyName("confidence")]
    public required IReadOnlyDictionary<string, double> Confidence
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brand")]
    public BrandProposal? Brand { get; init; }

    /// <summary>
    /// The captured page on this application's own storage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("screenshot_url")]
    [Format(FormatKind.Uri)]
    public string? ScreenshotUrl { get; init; }

    /// <summary>
    /// One sentence when a field was dropped rather than proposed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public string? Note { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Proposal? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Source.ValueEquals(other.Source)
            && Url.ValueEquals(other.Url)
            && Brief.ValueEquals(other.Brief)
            && Confidence.ValueEquals(other.Confidence)
            && Brand.ValueEquals(other.Brand)
            && ScreenshotUrl.ValueEquals(other.ScreenshotUrl)
            && Note.ValueEquals(other.Note)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Source);
        hash.AddValue(Url);
        hash.AddValue(Brief);
        hash.AddValue(Confidence);
        hash.AddValue(Brand);
        hash.AddValue(ScreenshotUrl);
        hash.AddValue(Note);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
