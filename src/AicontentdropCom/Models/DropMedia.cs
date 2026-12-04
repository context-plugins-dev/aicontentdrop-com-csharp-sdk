using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Models.Enums;

namespace AicontentdropCom.Models;

/// <summary>
/// Whether a piece of media is ready to show. <c>url</c> is present only while <c>status</c> is <c>ready</c>.
/// </summary>
public record DropMedia
{
    [JsonPropertyName("status")]
    public required StatusDropMedia Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
