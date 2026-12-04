using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// The reference was stored and its reading goes on in the background: a clip longer than 30 seconds, or an image or short clip whose reading outlasted the wait. GET /v1/engine/references/{id} reaches <c>ready</c>, or <c>failed</c> with <c>error_message</c>, by itself. <c>reference_url</c> can go into a brief already: a drop started from it waits for the reading, and reads the reference itself if the background reading was lost.
/// </summary>
public record ReferenceAnalyzing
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
    /// The same handle a ready answer carries.
    /// </summary>
    [JsonPropertyName("reference_url")]
    [Format(FormatKind.Uri)]
    public required string ReferenceUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("status")]
    public string Status { get; } = "analyzing";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
