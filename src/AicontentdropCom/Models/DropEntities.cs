using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

/// <summary>
/// Everything a drop has made, keyed by kind and then by id. An artifact enters once and is referenced afterwards, so ids stay stable for the life of the drop. Instructions sent to a producer, internal model ids and job references are not part of this projection and never appear.
/// </summary>
public record DropEntities
{
    /// <summary>
    /// The settled brief, at <c>current</c>: what is being made, for what, how long, on which recipe, and what a reference showed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("brief")]
    public IReadOnlyDictionary<string, DropBriefArtifact>? Brief
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("videos")]
    public IReadOnlyDictionary<string, DropMediaArtifact>? Videos
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("images")]
    public IReadOnlyDictionary<string, DropMediaArtifact>? Images
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ads")]
    public IReadOnlyDictionary<string, DropMediaArtifact>? Ads
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Research rows read for this drop.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("research")]
    public IReadOnlyDictionary<string, DropResearchArtifact>? Research
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Angles, each bound to the research ids it rests on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("concepts")]
    public IReadOnlyDictionary<string, DropConceptArtifact>? Concepts
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storyboards")]
    public IReadOnlyDictionary<string, DropStoryboardArtifact>? Storyboards
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The board this drop builds on, with its link.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("boards")]
    public IReadOnlyDictionary<string, DropBoardArtifact>? Boards
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quotes")]
    public IReadOnlyDictionary<string, DropQuote>? Quotes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The questions the drop is waiting on, at <c>current</c>, while it has any.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("questions")]
    public IReadOnlyDictionary<string, DropQuestionsArtifact>? Questions
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropEntities? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Brief.ValueEquals(other.Brief)
            && Videos.ValueEquals(other.Videos)
            && Images.ValueEquals(other.Images)
            && Ads.ValueEquals(other.Ads)
            && Research.ValueEquals(other.Research)
            && Concepts.ValueEquals(other.Concepts)
            && Storyboards.ValueEquals(other.Storyboards)
            && Boards.ValueEquals(other.Boards)
            && Quotes.ValueEquals(other.Quotes)
            && Questions.ValueEquals(other.Questions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Brief);
        hash.AddValue(Videos);
        hash.AddValue(Images);
        hash.AddValue(Ads);
        hash.AddValue(Research);
        hash.AddValue(Concepts);
        hash.AddValue(Storyboards);
        hash.AddValue(Boards);
        hash.AddValue(Quotes);
        hash.AddValue(Questions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
