using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

/// <summary>
/// While a research step reads its source pages live: the path of this site's own frames route for that view. Null once the reading is over.
/// </summary>
public record Live
{
    [JsonPropertyName("frames_path")]
    public required string FramesPath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
