using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// What is known about one stored reference, in words only. The media is never returned.
/// </summary>
public record ReferenceRead
{
    [JsonPropertyName("reference_id")]
    public required Guid ReferenceId { get; init; }

    [JsonPropertyName("kind")]
    public required KindImage Kind
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>analyzing</c> while it is being read, <c>ready</c> once the words are in, <c>failed</c> when the reading did not finish (<c>error_message</c> says why). A reading in the background reaches <c>ready</c> or <c>failed</c> by itself.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusReferenceRead Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What kind of material a reference is, as the reading judged it or as the caller set it: <c>cel_anime</c> (cel anime), <c>western_animation</c> (Western animation), <c>3d_animation</c> (3D animation), <c>live_action</c> (live action), <c>ugc</c> (a creator video), <c>product</c> (a product shot), <c>unknown</c> (not sure yet). It steers how a drop directs and reviews the work.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reference_class")]
    public ReferenceClass? ReferenceClass { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("confidence")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public double? Confidence { get; init; }

    /// <summary>
    /// What was seen in a reference, in words only: no frame, thumbnail or link to the media ever appears here. An answer always carries every list, empty when nothing of that kind was seen.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("facts")]
    public ReferenceFacts? Facts { get; init; }

    /// <summary>
    /// Only when <c>status</c> is <c>failed</c>: why, in plain words.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error_message")]
    public string? ErrorMessage { get; init; }

    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
