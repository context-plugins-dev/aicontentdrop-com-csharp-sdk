using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// One counted word and the rows behind it. The count is the length of <c>ids</c> — never a scaled, rounded or borrowed figure — so a caller can drill straight through to what was counted.
/// </summary>
public record DropCounter
{
    /// <summary>
    /// <c>formats</c> counts the proven ad formats ranked against the brief; <c>analysed</c> never means watched, so read <c>coverage</c> beside it.
    /// </summary>
    [JsonPropertyName("word")]
    public required Word Word
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of ids below.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    /// <summary>
    /// What was counted, in the words a person reads.
    /// </summary>
    [JsonPropertyName("label")]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How it was measured, when the word alone would overstate it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coverage")]
    public string? Coverage { get; init; }

    /// <summary>
    /// Which bucket of this drop's artifacts the ids live in.
    /// </summary>
    [JsonPropertyName("bucket")]
    public required Bucket Bucket
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ids")]
    public required IReadOnlyList<string> Ids
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropCounter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Word.ValueEquals(other.Word)
            && Count.ValueEquals(other.Count)
            && Label.ValueEquals(other.Label)
            && Coverage.ValueEquals(other.Coverage)
            && Bucket.ValueEquals(other.Bucket)
            && Ids.ValueEquals(other.Ids)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Word);
        hash.AddValue(Count);
        hash.AddValue(Label);
        hash.AddValue(Coverage);
        hash.AddValue(Bucket);
        hash.AddValue(Ids);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
