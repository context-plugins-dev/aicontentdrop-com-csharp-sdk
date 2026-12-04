using System;
using System.Text.Json.Serialization;
using AicontentdropCom.Core.Models;

namespace AicontentdropCom.Models;

public record CreditPack
{
    [JsonPropertyName("id")]
    public required string Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("credits")]
    public required int Credits { get; init; }

    [JsonPropertyName("price_usd")]
    public required double PriceUsd { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usd_per_credit")]
    public double? UsdPerCredit { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("one_time")]
    public bool? OneTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
