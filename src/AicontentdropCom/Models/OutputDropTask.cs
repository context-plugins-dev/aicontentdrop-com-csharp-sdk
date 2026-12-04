using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

public record OutputDropTask
{
    [JsonPropertyName("recreate_id")]
    public required Guid RecreateId { get; init; }

    [JsonPropertyName("adopted")]
    public required bool Adopted { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
