using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// The reference was stored and read. The media itself is never returned, and the file itself is deleted once it is read, and only the words are kept: <c>reference_url</c> names the stored reference for this account so a brief can point at it, and it is not a download link.
/// </summary>
public record ReferenceReady
{
    /// <summary>
    /// Reads the words back with GET /v1/engine/references/{id}.
    /// </summary>
    [JsonPropertyName("reference_id")]
    public required Guid ReferenceId { get; init; }

    [JsonPropertyName("kind")]
    public required KindImage Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Goes into POST /v1/engine/chat as <c>brief.reference: {"kind": "upload", "url": &lt;reference_url&gt;}</c>.
    /// </summary>
    [JsonPropertyName("reference_url")]
    [Format(FormatKind.Uri)]
    public required string ReferenceUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public string Status { get; } = "ready";

    /// <summary>
    /// What kind of material a reference is, as the reading judged it or as the caller set it: <c>cel_anime</c> (cel anime), <c>western_animation</c> (Western animation), <c>3d_animation</c> (3D animation), <c>live_action</c> (live action), <c>ugc</c> (a creator video), <c>product</c> (a product shot), <c>unknown</c> (not sure yet). It steers how a drop directs and reviews the work.
    /// </summary>
    [JsonPropertyName("reference_class")]
    public required ReferenceClass ReferenceClass
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How sure the reading is of the class, from 0 to 1.
    /// </summary>
    [JsonPropertyName("confidence")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public required double Confidence { get; init; }

    /// <summary>
    /// What was seen in a reference, in words only: no frame, thumbnail or link to the media ever appears here. An answer always carries every list, empty when nothing of that kind was seen.
    /// </summary>
    [JsonPropertyName("facts")]
    public required ReferenceFacts Facts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
