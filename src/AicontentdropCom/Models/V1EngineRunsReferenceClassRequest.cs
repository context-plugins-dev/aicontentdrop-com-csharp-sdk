using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

public record V1EngineRunsReferenceClassRequest
{
    /// <summary>
    /// Optional. When given it must be the drop's current revision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    [Minimum(0)]
    public int? Revision { get; init; }

    /// <summary>
    /// What kind of material a reference is, as the reading judged it or as the caller set it: <c>cel_anime</c> (cel anime), <c>western_animation</c> (Western animation), <c>3d_animation</c> (3D animation), <c>live_action</c> (live action), <c>ugc</c> (a creator video), <c>product</c> (a product shot), <c>unknown</c> (not sure yet). It steers how a drop directs and reviews the work.
    /// </summary>
    [JsonPropertyName("reference_class")]
    public required ReferenceClass ReferenceClass
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
