using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;
using AicontentdropCom.Core.Validation;
using AicontentdropCom.Core.Validation.Attributes;

namespace AicontentdropCom.Models;

public record SourceDropToolGroup
{
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// This site's own copy of the page as it was read. Absent when the page was blocked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capture_url")]
    [Format(FormatKind.Uri)]
    public string? CaptureUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("read_at")]
    public DateTimeOffset? ReadAt { get; init; }

    /// <summary>
    /// A login wall or an error page: nothing of it was kept.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blocked")]
    public bool? Blocked { get; init; }

    /// <summary>
    /// Which source the page belongs to, by its public name.
    /// </summary>
    [JsonPropertyName("label")]
    public required string Label
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
