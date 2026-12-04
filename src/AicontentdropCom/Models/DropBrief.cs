using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Extensions;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// What is being made, for what, how long, on which recipe. Every field is optional: a brief is filled in as it is settled. <c>reference_class</c> and <c>reference_facts</c> are settings, not questions: send the <c>facts</c> POST /v1/engine/analyze answered to skip the drop's own reading step, which otherwise copies that reading, or waits for it while a long clip is still being read; send a class to choose it yourself.
/// </summary>
public record DropBrief
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeEnum? Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("goal")]
    public Goal? Goal { get; init; }

    /// <summary>
    /// Running time in seconds. A still image has none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("duration_s")]
    public DurationS? DurationS { get; init; }

    /// <summary>
    /// Which recipe to follow. GET /v1/engine/lanes says which ones are open for this account; a closed one is refused with its reason.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lane")]
    public Lane? Lane { get; init; }

    /// <summary>
    /// Where the material comes from. <c>upload</c> carries its url (for a reference read by POST /v1/engine/analyze, the <c>reference_url</c> it answered) and <c>template</c> its template id; a reference missing either is not one.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reference")]
    public Reference? Reference { get; init; }

    /// <summary>
    /// A pinned model. Absent means the recipe's own default, revealed before anything is charged.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("model")]
    public IReadOnlyDictionary<string, JsonElement>? Model
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DropBrief? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Goal.ValueEquals(other.Goal)
            && DurationS.ValueEquals(other.DurationS)
            && Lane.ValueEquals(other.Lane)
            && Reference.ValueEquals(other.Reference)
            && Model.ValueEquals(other.Model)
            && ReferenceClass.ValueEquals(other.ReferenceClass)
            && ReferenceFacts.ValueEquals(other.ReferenceFacts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Goal);
        hash.AddValue(DurationS);
        hash.AddValue(Lane);
        hash.AddValue(Reference);
        hash.AddValue(Model);
        hash.AddValue(ReferenceClass);
        hash.AddValue(ReferenceFacts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
